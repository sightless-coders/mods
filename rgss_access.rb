# RGSS Access, v0.1
#
# Screen reader access for RPG Maker XP, VX and VX Ace games.
#
# The script does not speak by itself. It writes what the game shows to a small text file next to the
# game, and the companion (companion/rgss-access.ps1) speaks it through the screen reader. That is the
# same shape as our other mods, and it avoids depending on how a particular RGSS build exposes
# Windows calls.
#
# Put this script at the BOTTOM of the game's script list, below everything else, or install it with
# the patcher described in README.md. It has to load after the classes it aliases, and it only reads;
# it never changes the game's data.

module RGSSAccess
  FILE_NAME = 'rgss_access_speech.txt'
  KEEP = 40

  @records = []
  @sequence = 0
  @last = ''

  class << self
    attr_reader :last

    # Escape codes the game puts in its text: colours, actor names, variables, gold.
    def clean(text)
      s = text.to_s.dup
      s = s.gsub(/\\[Cc]\[\d+\]/, '')
      s = s.gsub(/\\[Nn]\[(\d+)\]/) do
        actor = ($game_actors && $game_actors[$1.to_i])
        actor ? actor.name.to_s : ''
      end
      s = s.gsub(/\\[Vv]\[(\d+)\]/) do
        value = ($game_variables && $game_variables[$1.to_i])
        value.nil? ? '' : value.to_s
      end
      s = s.gsub(/\\[Gg]/, 'gold')
      s = s.gsub(/\\[.!|><^{}]/, '')
      s = s.gsub(/\s+/, ' ')
      s.strip
    end

    def say(text, interrupt = true)
      line = clean(text)
      return if line.empty?

      @last = line
      @sequence += 1
      @records << [@sequence, interrupt ? 1 : 0, line]
      @records.shift while @records.size > KEEP
      flush
      line
    end

    def say_lines(lines, interrupt = true)
      Array(lines).each { |line| say(line, interrupt) }
    end

    def say_choices(choices)
      labels = []
      Array(choices).each_with_index do |choice, i|
        text = clean(choice)
        labels << "#{i + 1}. #{text}" unless text.empty?
      end
      say("Choices. #{labels.join('. ')}.") unless labels.empty?
    end

    def flush
      out = ["#rgss-access 1"]
      @records.each { |seq, interrupt, text| out << "#{seq}\t#{interrupt}\t#{text}" }
      File.open(FILE_NAME, 'wb') { |f| f.write(out.join("\n") + "\n") }
    rescue StandardError
      # The game folder may be read only; saying nothing is better than crashing the game.
      nil
    end
  end
end

# --- the message window, page by page ----------------------------------------------------------

if defined?(Window_Message)
  class Window_Message
    alias_method :rgss_access_start_message, :start_message unless method_defined?(:rgss_access_start_message)

    def start_message
      rgss_access_start_message
      RGSSAccess.say_lines($game_message.texts)
    rescue StandardError
      nil
    end
  end
end

# --- choices, numbered -------------------------------------------------------------------------

if defined?(Window_ChoiceList)
  class Window_ChoiceList
    alias_method :rgss_access_start, :start unless method_defined?(:rgss_access_start)

    def start
      rgss_access_start
      RGSSAccess.say_choices($game_message.choices)
    rescue StandardError
      nil
    end
  end
end

# --- number input ------------------------------------------------------------------------------

if defined?(Window_NumberInput)
  class Window_NumberInput
    alias_method :rgss_access_start, :start unless method_defined?(:rgss_access_start)

    def start
      rgss_access_start
      RGSSAccess.say('Enter a number.')
    rescue StandardError
      nil
    end
  end
end

# --- battle log --------------------------------------------------------------------------------

if defined?(Window_BattleLog)
  class Window_BattleLog
    alias_method :rgss_access_add_text, :add_text unless method_defined?(:rgss_access_add_text)

    def add_text(text)
      rgss_access_add_text(text)
      RGSSAccess.say(text)
    rescue StandardError
      nil
    end
  end
end

# --- the help window: item and skill descriptions ----------------------------------------------

if defined?(Window_Help)
  class Window_Help
    alias_method :rgss_access_set_text, :set_text unless method_defined?(:rgss_access_set_text)

    def set_text(text)
      rgss_access_set_text(text)
      RGSSAccess.say(text)
    rescue StandardError
      nil
    end
  end
end

# --- cursor movement in any command window -----------------------------------------------------

if defined?(Window_Selectable)
  class Window_Selectable
    alias_method :rgss_access_update_cursor, :update_cursor unless method_defined?(:rgss_access_update_cursor)

    def update_cursor
      rgss_access_update_cursor
      return unless respond_to?(:command_name) && index >= 0
      name = command_name(index)
      RGSSAccess.say(name) if name && !name.to_s.empty?
    rescue StandardError
      nil
    end
  end
end

# --- the map name, whenever a map is set up ----------------------------------------------------

if defined?(Game_Map)
  class Game_Map
    alias_method :rgss_access_setup, :setup unless method_defined?(:rgss_access_setup)

    def setup(map_id)
      rgss_access_setup(map_id)
      name = display_name
      RGSSAccess.say(name) if name && !name.to_s.empty?
    rescue StandardError
      nil
    end
  end
end

# --- the name of each scene as it opens --------------------------------------------------------

{
  'Scene_Title' => 'Title screen',
  'Scene_Menu' => 'Menu',
  'Scene_Item' => 'Items',
  'Scene_Skill' => 'Skills',
  'Scene_Equip' => 'Equipment',
  'Scene_Status' => 'Status',
  'Scene_Save' => 'Save',
  'Scene_Load' => 'Load',
  'Scene_Shop' => 'Shop',
  'Scene_Battle' => 'Battle',
  'Scene_Gameover' => 'Game over'
}.each do |class_name, spoken|
  next unless Object.const_defined?(class_name)

  klass = Object.const_get(class_name)
  klass.class_eval do
    alias_method :rgss_access_scene_start, :start unless method_defined?(:rgss_access_scene_start)
    define_method(:start) do
      rgss_access_scene_start
      RGSSAccess.say(spoken, false)
    rescue StandardError
      nil
    end
  end
end
