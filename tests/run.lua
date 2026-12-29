-- Offline tests for Coromon Access.
--
-- Runs the mod the way chalchiu does, against stand-ins for the game modules it touches, and checks
-- what lands in speech.txt. It cannot prove the game behaves like these stand-ins, but it catches
-- typos, nil errors and wrong hook wiring before anything reaches a game.
--
-- Usage: lua5.1 tests/run.lua /path/to/chalchiu-checkout

local chalchiuRoot = assert(arg and arg[1], "pass the path to a chalchiu checkout")
local modRoot = (arg[2] or "."):gsub("/$", "")

local failures = 0
local function check(condition, message)
  if not condition then
    failures = failures + 1
    print("FAIL: " .. message)
  end
end

---------------------------------------------------------------------------------------------------
-- What C++ normally provides
---------------------------------------------------------------------------------------------------

local files = {}
chalchiu = {
  log = function(level, message)
    if level == "error" then print("LOG ERROR: " .. message) end
  end,
  read_mod_file = function(id, name) return files[id .. "/" .. name] end,
  write_mod_file = function(id, name, content) files[id .. "/" .. name] = content; return true end,
  mods = function() return {} end,
  version = "3.4.0",
}

local keyListener
Runtime = { addEventListener = function(_, name, fn) if name == "key" then keyListener = fn end end }
system = { getInfo = function() return "Coromon" end }

local function press(keyName)
  keyListener({ keyName = keyName, phase = "down" })
  keyListener({ keyName = keyName, phase = "up" })
end

---------------------------------------------------------------------------------------------------
-- Game stand-ins
---------------------------------------------------------------------------------------------------

local dialog = {}
function dialog:addText(textOrTexts) self.added = textOrTexts end
function dialog:addQuestion(answers, onAnswer) self.answers = answers; self.onAnswer = onAnswer end
function dialog:addQuestionAndShowGold(answers) self.answers = answers end
function dialog:addQuestionAndOptionallyShowTrainerHubRecoveriesLeft(answers) self.answers = answers end

local battleDialog = {}
function battleDialog:addText(textOrTexts) self.added = textOrTexts end
function battleDialog:setHeaderText(headerText) self.header = headerText end
function battleDialog:addQuestion(answers) self.answers = answers end

local corner = {}
function corner:addText(textOrTexts) self.added = textOrTexts end

local speakerDef = {}
function speakerDef:getRogueDialogSpeakerName() return "Maya" end
local rogue = {}
function rogue:addText(speaker, expression, textOrTexts) self.last = textOrTexts end
function rogue:setAnswersForLastText(answers) self.answers = answers end

local MessagePopup = {}
function MessagePopup:new(text, onComplete) self.text = text end
function MessagePopup:newImportant(text) self.text = text end
function MessagePopup:newCustom(options) self.options = options end

local MessageToast = {}
function MessageToast:showAndHide(text, options) self.last = text; self.options = options end

-- The bars, the tutorial slides and the menus, loaded later the way the game loads them
local topBar = {}
function topBar:setText(text, fillColor) self.text = text end
local bottomBar = {}
function bottomBar:setText(text, fillColor) self.text = text end
local listHeader = {}
function listHeader:setText(text) self.text = text end
local slide = {}
function slide:addText(text, offset) self.text = text end
function slide:addTitle(title) self.title = title end
local pauseMenu = {}
function pauseMenu:createInstance(onShow) self.created = true end
local menuBuilder = {}
function menuBuilder:showScreen(screenName, screenParams) self.shown = screenName end

package.preload["classes.interface.UITopBar"] = function() return topBar end
package.preload["classes.interface.UIBottomBar"] = function() return bottomBar end
package.preload["classes.interface.UIContentContainerWithHeader"] = function() return listHeader end
package.preload["classes.interface.dialog.slideViewOverlayBuilder"] = function() return slide end
package.preload["classes.interface.pauseMenu"] = function() return pauseMenu end
package.preload["classes.modules.interface.menuBuilder"] = function() return menuBuilder end

local squad = {
  {
    getMonsterData = function() return { getName = function() return "Swurmy" end } end,
    getLevel = function() return 7 end,
    getHealth = function() return 21 end,
    getMaxHealth = function() return 30 end,
    isFainted = function() return false end,
  },
  {
    getMonsterData = function() return { getName = function() return "Toruga" end } end,
    getLevel = function() return 5 end,
    getHealth = function() return 0 end,
    getMaxHealth = function() return 24 end,
    isFainted = function() return true end,
  },
}
playerMonsters = { getSquad = function() return squad end }
worldHelper = { getWorldLocation = function() return "luxSolisRoute" end }
worldLocationUtility = { getLocalised = function(_, uid) return uid == "luxSolisRoute" and "Lux Solis Route" or uid end }
playerCurrency = { getGold = function() return 1250 end }

package.loaded["classes.interface.dialog.dialog"] = dialog
package.loaded["classes.interface.dialog.battleDialog"] = battleDialog
package.loaded["classes.interface.dialog.BattleCornerDialog"] = corner
package.loaded["classes.interface.dialog.RogueDialog"] = rogue
package.loaded["classes.interface.overlays.MessageToast"] = MessageToast
package.loaded["classes.interface.overlays.MessagePopup"] = MessagePopup

-- Screens: one already loaded when the mod starts, one the game requires later
local titleScreen = { new = function() return "title" end }
local itemScreen = { new = function() return "items" end }
package.loaded["classes.interface.screens.titleScreen"] = titleScreen
package.preload["classes.interface.screens.itemScreen"] = function() return itemScreen end

---------------------------------------------------------------------------------------------------
-- Load the runtime and the mod the way chalchiu does
---------------------------------------------------------------------------------------------------

dofile(chalchiuRoot .. "/src/runtime.lua")

local function loadMod(folder, id)
  local env = setmetatable({}, { __index = _G })
  env.globals = _G
  env.detour = chalchiu.detour
  chalchiu._bind_mod_env(env, id)

  local cache = {}
  env.require = function(name)
    if cache[name] == nil then
      local chunk = assert(loadfile(folder .. name:gsub("%.", "/") .. ".lua"))
      setfenv(chunk, env)
      cache[name] = chunk()
    end
    return cache[name]
  end

  local chunk = assert(loadfile(folder .. "init.lua"))
  setfenv(chunk, env)
  local ok, info = pcall(chunk)
  check(ok, "mod failed to load: " .. tostring(info))
  return info
end

local info = loadMod(modRoot .. "/", "coromon_access")
check(type(info) == "table" and info.name == "Coromon Access", "mod returns its name")
check(type(info.description) == "string" and #info.description <= 160, "description is short")

local function speechFile()
  return files["coromon_access/speech.txt"] or ""
end

local function records()
  local list = {}
  for line in speechFile():gmatch("[^\n]+") do
    local seq, interrupt, body = line:match("^(%d+)\t(%d)\t(.*)$")
    if seq then list[#list + 1] = { seq = tonumber(seq), interrupt = tonumber(interrupt), text = body } end
  end
  return list
end

local function lastText()
  local list = records()
  return list[#list] and list[#list].text or ""
end

local function spoke(fragment)
  for _, record in ipairs(records()) do
    if record.text:find(fragment, 1, true) then return true end
  end
  return false
end

---------------------------------------------------------------------------------------------------
-- Scenarios
---------------------------------------------------------------------------------------------------

check(speechFile():match("^#coromon%-access 1\n"), "speech file starts with the header")

-- Dialog: markup stripped, spoken as soon as the game adds it
dialog:addText("Careful, the <c>bridge</c> is out!")
check(dialog.added == "Careful, the <c>bridge</c> is out!", "dialog text still reaches the game untouched")
check(lastText() == "Careful, the bridge is out!", "dialog line spoken without markup, got: " .. lastText())
check(records()[#records()].interrupt == 1, "a dialog line interrupts what is being said")

-- Several pages in one call
dialog:addText({ "Page one.", "Page two." })
check(spoke("Page one.") and spoke("Page two."), "every page of a multi-page dialog is spoken")

-- Pages that are small tables holding the text, not plain strings
dialog:addText({ { text = "A page in a table." }, "A plain page." })
check(spoke("A page in a table.") and spoke("A plain page."), "table pages are read from their text field")

-- Choices, numbered
dialog:addQuestion({ "Yes", "No" }, function() end)
check(spoke("Choices. 1. Yes. 2. No."), "choices are numbered and spoken")
check(type(dialog.onAnswer) == "function", "the game's answer callback is passed through")

-- Battle text
battleDialog:addText("Swurmy used Scratch!")
check(spoke("Swurmy used Scratch!"), "battle text is spoken")

-- Rogue dialog keeps the speaker
rogue:addText(speakerDef, "neutral", "You again?")
check(spoke("Maya. You again?"), "rogue dialog says who is speaking")

-- Corner dialog
corner:addText("You won the dome.")
check(spoke("You won the dome."), "corner dialog text is spoken")

-- Toasts do not interrupt, they queue behind whatever is being said
local before = #records()
MessageToast:showAndHide("Picked up 3 Potent Spice.", { intent = "success" })
local list = records()
check(#list > before and list[#list].text == "Picked up 3 Potent Spice." and list[#list].interrupt == 0,
  "toast spoken without interrupting")

-- Message boxes
MessagePopup:new("You cannot swim here.")
check(spoke("You cannot swim here."), "a message box is spoken")
MessagePopup:newImportant("Your squad is full.")
check(spoke("Your squad is full."), "an important message box is spoken")
MessagePopup:newCustom({ text = "A custom box.", other = 1 })
check(spoke("A custom box."), "a custom message box is read from its text field")
MessagePopup:newCustom({ nothing = true })
check(true, "a custom box with no text does not fail")

-- Screen names: said when a screen opens, whether it was already loaded or is loaded later
titleScreen:new()
check(lastText() == "Title screen", "a screen already loaded when the mod starts is announced when it opens, got: " .. lastText())
local items = require("classes.interface.screens.itemScreen")
items:new()
check(lastText() == "Items", "a screen loaded later is announced when it opens, got: " .. lastText())
check(itemScreen.new ~= nil, "the screen's own new still runs")

-- Hotkeys
press("f6")
check(lastText() == "You are on the Items screen.", "F6 says which screen you are on, got: " .. lastText())

press("f2")
check(spoke("Swurmy, level 7, 21 of 30 health"), "F2 reads the squad, got: " .. lastText())
check(spoke("Toruga, level 5, fainted"), "a fainted Coromon is called fainted")

press("f3")
check(lastText() == "You are in Lux Solis Route.", "F3 says where you are, got: " .. lastText())

press("f4")
check(lastText() == "1250 gold.", "F4 says the gold, got: " .. lastText())

press("f1")
check(lastText() == "1250 gold.", "F1 repeats the last line")

press("f5")
local count = #records()
check(lastText() == "Speech off.", "F5 says speech is off")
dialog:addText("This should be silent.")
check(#records() == count, "nothing is spoken while muted")
press("f5")
check(lastText() == "Speech on.", "F5 turns speech back on")
dialog:addText("Back again.")
check(lastText() == "Back again.", "speech works again after unmuting")

-- The file never grows without bound
for i = 1, 80 do dialog:addText("Line " .. i) end
check(#records() <= 40, "speech file keeps at most 40 records, has " .. #records())
check(lastText() == "Line 80", "the newest line is still there")

---------------------------------------------------------------------------------------------------
-- The bars, the tutorial slides and the menus
---------------------------------------------------------------------------------------------------

-- The bars carry the place name, the button hints and a list's title. Nothing else says them.
local top = require("classes.interface.UITopBar")
top:setText("Lux Solis Route")
check(lastText() == "Lux Solis Route", "the top bar's place name is spoken, got: " .. lastText())

local bottom = require("classes.interface.UIBottomBar")
bottom:setText("Press <c>Escape</c> to go back")
check(lastText() == "Press Escape to go back", "a bottom bar hint is spoken without markup, got: " .. lastText())
check(bottom.text == "Press <c>Escape</c> to go back", "bar text still reaches the game untouched")

local header = require("classes.interface.UIContentContainerWithHeader")
header:setText("Monster storage")
check(lastText() == "Monster storage", "a list's header is spoken, got: " .. lastText())

-- The tutorial and story slides, which the dialog hooks never see
local slides = require("classes.interface.dialog.slideViewOverlayBuilder")
slides:addTitle("Catching Coromon")
check(lastText() == "Catching Coromon", "a slide's title is spoken, got: " .. lastText())
slides:addText("Hold the arrow keys to walk.", 40)
check(lastText() == "Hold the arrow keys to walk.", "a slide's paragraph is spoken, got: " .. lastText())

-- The pause menu is its own object, not one of the named screens
local pause = require("classes.interface.pauseMenu")
pause:createInstance(function() end)
check(lastText() == "Pause menu", "the pause menu announces itself, got: " .. lastText())
press("f6")
check(lastText() == "You are on the Pause menu screen.", "F6 knows the pause menu, got: " .. lastText())

-- Anything else the menu builder opens is named from the game's own name for it, tidied
local builder = require("classes.modules.interface.menuBuilder")
builder:showScreen("settings_audio", {})
check(lastText() == "settings audio", "an unknown screen is named from the game's name for it, got: " .. lastText())
builder:showScreen("items", {})
check(lastText() == "settings audio", "a screen the named list covers is not said twice")
check(builder.shown == "items", "the game's own showScreen still runs")

-- Battle header: who the battle is against
battleDialog:setHeaderText("Trainer battle")
check(lastText() == "Trainer battle", "a battle header is spoken, got: " .. lastText())

-- Two hooks noticing the same thing at the same instant say it once
local newestSeq = records()[#records()].seq
MessageToast:showAndHide("You found a Potent Spice.")
local firstSeq = records()[#records()].seq
MessageToast:showAndHide("You found a Potent Spice.")
local secondSeq = records()[#records()].seq
check(firstSeq == newestSeq + 1, "a new line is written once")
check(secondSeq == firstSeq, "the same line twice in one instant is said once")

---------------------------------------------------------------------------------------------------
-- A folder renamed after unzipping still gets its speech file
---------------------------------------------------------------------------------------------------

local realWrite = chalchiu.write_mod_file
chalchiu.write_mod_file = function(id, name, content)
  if id == "coromon_access" then return false end
  files[id .. "/" .. name] = content
  return true
end
chalchiu.mods = function() return { { name = "Coromon Access", id = "Coromon_Access" } } end
dialog:addText("Renamed folder.")
check((files["Coromon_Access/speech.txt"] or ""):find("Renamed folder.", 1, true) ~= nil,
  "the mod asks the loader for its own folder name when the usual one fails")
chalchiu.write_mod_file = realWrite

---------------------------------------------------------------------------------------------------
-- Result
---------------------------------------------------------------------------------------------------

if failures == 0 then
  print("All checks passed (" .. #records() .. " records in the speech file)")
else
  print(failures .. " check(s) failed")
  os.exit(1)
end
