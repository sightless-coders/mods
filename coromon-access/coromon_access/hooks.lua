-- Where the words come from: the game's own dialog objects, its bars and its notification toasts.
--
-- Every hook here reads what the game was about to show and speaks it, then lets the game carry on
-- untouched. Nothing is replaced, so a failure in here cannot change what the game draws.

local textutil = require("text")

local hooks_mod = {}

local function sayPages(speech, value)
  local pages = textutil.pages(value)
  for i = 1, #pages do
    speech.say(pages[i], true)
  end
end

local function speakerName(speaker)
  if type(speaker) == "table" then
    local ok, name = pcall(function() return speaker:getRogueDialogSpeakerName() end)
    if ok and name ~= nil then
      return textutil.clean(name)
    end
    return ""
  end
  return textutil.clean(speaker)
end

local function sayAnswers(speech, answers)
  if type(answers) ~= "table" then
    return
  end
  local labels = {}
  for i = 1, #answers do
    local label = textutil.answerLabel(answers[i])
    if label ~= "" then
      labels[#labels + 1] = i .. ". " .. label
    end
  end
  if #labels > 0 then
    speech.say("Choices. " .. table.concat(labels, ". ") .. ".", true)
  end
end

local function wrapText(speech, module, name, withSpeaker)
  if type(module) ~= "table" or type(module[name]) ~= "function" then
    return false
  end
  detour(module, name, function(original, self, first, second, third, ...)
    local ok, err = pcall(function()
      if withSpeaker then
        local who = speakerName(first)
        local pages = textutil.pages(third)
        for i = 1, #pages do
          speech.say(who ~= "" and (who .. ". " .. pages[i]) or pages[i], true)
        end
      else
        sayPages(speech, first)
      end
    end)
    if not ok then
      log.error("could not speak a line: " .. tostring(err))
    end
    return original(self, first, second, third, ...)
  end)
  return true
end

-- Text the game puts in a bar or a header: the place name on the top bar, the hint on the bottom
-- bar, the title over a list. These are the game's own prompts, and a blind player gets none of them
-- from anywhere else. Not interrupting, so a line being read is not cut off by a bar changing.
local function wrapBarText(speech, module, name)
  if type(module) ~= "table" or type(module[name]) ~= "function" then
    return false
  end
  detour(module, name, function(original, self, value, ...)
    local ok, err = pcall(function()
      local line = textutil.clean(value)
      if line ~= "" then
        speech.say(line, false)
      end
    end)
    if not ok then
      log.error("could not speak a bar: " .. tostring(err))
    end
    return original(self, value, ...)
  end)
  return true
end

local function wrapAnswers(speech, module, name)
  if type(module) ~= "table" or type(module[name]) ~= "function" then
    return false
  end
  detour(module, name, function(original, self, answers, ...)
    local ok, err = pcall(sayAnswers, speech, answers)
    if not ok then
      log.error("could not speak the choices: " .. tostring(err))
    end
    return original(self, answers, ...)
  end)
  return true
end

function hooks_mod.install(speech)
  -- Ordinary conversations, the ones that open a dialog box over the world.
  hooks.add("classes.interface.dialog.dialog", function(module)
    wrapText(speech, module, "addText", false)
    wrapAnswers(speech, module, "addQuestion")
    wrapAnswers(speech, module, "addQuestionAndShowGold")
    wrapAnswers(speech, module, "addQuestionAndOptionallyShowTrainerHubRecoveriesLeft")
  end)

  -- Battle text: what happened this turn, and who the battle is against.
  hooks.add("classes.interface.dialog.battleDialog", function(module)
    wrapText(speech, module, "addText", false)
    wrapAnswers(speech, module, "addQuestion")
    wrapBarText(speech, module, "setHeaderText")
  end)

  -- The corner dialog used inside some battle flows.
  hooks.add("classes.interface.dialog.BattleCornerDialog", function(module)
    wrapText(speech, module, "addText", false)
    wrapAnswers(speech, module, "addQuestion")
  end)

  -- Rogue mode dialogs carry the speaker with every line.
  hooks.add("classes.interface.dialog.RogueDialog", function(module)
    wrapText(speech, module, "addText", true)
    wrapAnswers(speech, module, "setAnswersForLastText")
  end)

  -- Tutorial and story slides: a page with a picture, a title and a paragraph. This is the path the
  -- game's own tutorial takes, and none of the dialog hooks above ever see it.
  hooks.add("classes.interface.dialog.slideViewOverlayBuilder", function(module)
    if type(module) ~= "table" then
      return
    end
    wrapText(speech, module, "addText", false)
    wrapText(speech, module, "addTitle", false)
  end)

  -- The bars: where you are, what the buttons do, what a list is called.
  hooks.add("classes.interface.UITopBar", function(module)
    wrapBarText(speech, module, "setText")
  end)
  hooks.add("classes.interface.UIBottomBar", function(module)
    wrapBarText(speech, module, "setText")
  end)
  hooks.add("classes.interface.UIContentContainerWithHeader", function(module)
    wrapBarText(speech, module, "setText")
  end)

  -- The bigger message boxes: a page of text with a close button.
  hooks.add("classes.interface.overlays.MessagePopup", function(module)
    if type(module) ~= "table" then
      return
    end

    local function wrap(name)
      if type(module[name]) ~= "function" then
        return
      end
      detour(module, name, function(original, self, first, ...)
        local ok, err = pcall(function()
          local line = textutil.clean(first)
          if line ~= "" then
            speech.say(line, true)
          end
        end)
        if not ok then
          log.error("could not speak a message box: " .. tostring(err))
        end
        return original(self, first, ...)
      end)
    end

    wrap("new")
    wrap("newImportant")
    -- newCustom takes an options table; read the text out of the usual fields if they are there
    if type(module.newCustom) == "function" then
      detour(module, "newCustom", function(original, self, options, ...)
        local ok, err = pcall(function()
          if type(options) ~= "table" then
            return
          end
          for _, key in ipairs({ "text", "message", "title", "description" }) do
            local line = textutil.clean(options[key])
            if line ~= "" then
              speech.say(line, true)
              return
            end
          end
        end)
        if not ok then
          log.error("could not speak a custom message box: " .. tostring(err))
        end
        return original(self, options, ...)
      end)
    end
  end)

  -- The short popups: item picked up, level up, "you need a Coromon that can swim".
  hooks.add("classes.interface.overlays.MessageToast", function(module)
    if type(module) ~= "table" or type(module.showAndHide) ~= "function" then
      return
    end
    detour(module, "showAndHide", function(original, self, value, options, ...)
      local ok, err = pcall(function()
        local line = textutil.clean(value)
        if line ~= "" then
          speech.say(line, false)
        end
      end)
      if not ok then
        log.error("could not speak a toast: " .. tostring(err))
      end
      return original(self, value, options, ...)
    end)
  end)
end

return hooks_mod
