-- Where the words come from: the game's own dialog objects and its notification toasts.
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

local function wrapText(speech, module, name, withSpeaker, moduleName)
  if type(module) ~= "table" or type(module[name]) ~= "function" then
    log.warn("nothing to hook: " .. tostring(moduleName) .. "." .. name .. " is not a function in this game version")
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

local function wrapAnswers(speech, module, name, moduleName)
  if type(module) ~= "table" or type(module[name]) ~= "function" then
    log.warn("nothing to hook: " .. tostring(moduleName) .. "." .. name .. " is not a function in this game version")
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
  local DIALOG = "classes.interface.dialog.dialog"
  hooks.add(DIALOG, function(module)
    wrapText(speech, module, "addText", false, DIALOG)
    wrapAnswers(speech, module, "addQuestion", DIALOG)
    wrapAnswers(speech, module, "addQuestionAndShowGold", DIALOG)
    wrapAnswers(speech, module, "addQuestionAndOptionallyShowTrainerHubRecoveriesLeft", DIALOG)
  end)

  -- Battle text: what happened this turn.
  local BATTLE = "classes.interface.dialog.battleDialog"
  hooks.add(BATTLE, function(module)
    wrapText(speech, module, "addText", false, BATTLE)
    wrapAnswers(speech, module, "addQuestion", BATTLE)
  end)

  -- The corner dialog used inside some battle flows.
  local CORNER = "classes.interface.dialog.BattleCornerDialog"
  hooks.add(CORNER, function(module)
    wrapText(speech, module, "addText", false, CORNER)
    wrapAnswers(speech, module, "addQuestion", CORNER)
  end)

  -- Rogue mode dialogs carry the speaker with every line.
  local ROGUE = "classes.interface.dialog.RogueDialog"
  hooks.add(ROGUE, function(module)
    wrapText(speech, module, "addText", true, ROGUE)
    wrapAnswers(speech, module, "setAnswersForLastText", ROGUE)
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
