# Offline tests for RGSS Access.
#
# Loads the script in plain Ruby, where none of the RGSS classes exist, so only the part that turns
# the game's text into speech lines runs. It cannot prove the game behaves as expected; it proves the
# text handling and the speech file are right.
#
# Usage: ruby tests/run.rb

failures = 0
def check(condition, message)
  if condition
    true
  else
    puts "FAIL: #{message}"
    false
  end
end

dir = File.join(__dir__, 'tmp')
Dir.mkdir(dir) unless Dir.exist?(dir)
begin
  Dir.chdir(dir) do
    # The game's globals, as much as the script touches
    actor = Struct.new(:name)
    $game_actors = { 1 => actor.new('Aluxes'), 2 => actor.new('Basil') }
    $game_variables = { 3 => 42 }

    load File.expand_path('../rgss_access.rb', __dir__)

    def speech_file
      File.read('rgss_access_speech.txt')
    end

    def records
      speech_file.lines.drop(1).map do |line|
        seq, interrupt, text = line.chomp.split("\t", 3)
        { seq: seq.to_i, interrupt: interrupt.to_i, text: text }
      end
    end

    failures += 1 unless check(RGSSAccess.clean('\C[2]Hello \N[1], you have \V[3] gold.').include?('Hello Aluxes'), 'colour codes are dropped, actor names and variables are filled in')
    failures += 1 unless check(RGSSAccess.clean('\G is gold').include?('gold'), 'the gold code becomes the word gold')
    failures += 1 unless check(RGSSAccess.clean("Two\nlines").include?('Two lines'), 'newlines become spaces')
    failures += 1 unless check(RGSSAccess.clean('\C[1]').empty?, 'a line that is only codes is empty')

    RGSSAccess.say('The door is locked.')
    failures += 1 unless check(speech_file.start_with?("#rgss-access 1\n"), 'the file starts with the header')
    failures += 1 unless check(records.last[:text] == 'The door is locked.', 'the line reaches the file')
    failures += 1 unless check(records.last[:interrupt] == 1, 'a message interrupts')

    RGSSAccess.say('Quiet notice', false)
    failures += 1 unless check(records.last[:interrupt] == 0, 'a notice does not interrupt')

    RGSSAccess.say('   ')
    failures += 1 unless check(records.size == 2, 'an empty line is not written')

    RGSSAccess.say_choices(['Yes', 'No'])
    failures += 1 unless check(records.last[:text] == 'Choices. 1. Yes. 2. No.', "choices are numbered, got: #{records.last[:text]}")

    RGSSAccess.say_lines(['Page one.', 'Page two.'])
    failures += 1 unless check(records.last[:text] == 'Page two.', 'every page is written')

    80.times { |i| RGSSAccess.say("Line #{i}") }
    failures += 1 unless check(records.size <= 40, "the file keeps at most 40 lines, has #{records.size}")
    failures += 1 unless check(records.last[:text] == 'Line 79', 'the newest line is kept')
  end
ensure
  Dir.chdir(__dir__)
  Dir.entries(dir).each { |f| File.delete(File.join(dir, f)) unless f.start_with?('.') } if Dir.exist?(dir)
end

if failures.zero?
  puts 'All checks passed'
else
  puts "#{failures} check(s) failed"
  exit 1
end
