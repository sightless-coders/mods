-- Coromon Access: speech for Coromon, through the screen reader.
--
-- Written against Coromon v1.5.4 and the chalchiu mod loader (see docs/game/1.5.4 in chalchiu).
-- Read what it does and what it has not been tested on in README.md.

local speech = require("speech")
local hooks_mod = require("hooks")
local status = require("status")

local config = settings.define({
  { key = "speak", label = "Speak the game", type = "boolean", default = true,
    description = "Off mutes everything without unloading the mod." },
  { key = "repeatKey", label = "Key: say the last line again", type = "key", default = "f1" },
  { key = "squad", label = "Key: read the squad", type = "key", default = "f2" },
  { key = "place", label = "Key: where am I", type = "key", default = "f3" },
  { key = "gold", label = "Key: how much gold", type = "key", default = "f4" },
  { key = "mute", label = "Key: mute or unmute", type = "key", default = "f5" },
})

local function applyMute()
  speech.setMuted(not config.speak)
end

applyMute()
speech.start()
config:onChange(function(key)
  if key == "speak" then
    applyMute()
    if config.speak then
      speech.say("Speech on.", true)
    end
  end
end)

hooks_mod.install(speech)

local function report(fn)
  local ok, line = pcall(fn)
  speech.say(ok and line or "That is not readable here.", true)
end

hotkeys.add(function() return config.repeatKey end, function() speech.repeatLast() end, "Say the last line again")
hotkeys.add(function() return config.squad end, function() report(status.squad) end, "Read the squad")
hotkeys.add(function() return config.place end, function() report(status.place) end, "Where am I")
hotkeys.add(function() return config.gold end, function() report(status.gold) end, "How much gold")
hotkeys.add(function() return config.mute end, function()
  if config.speak then
    speech.say("Speech off.", true) -- said before the mute takes effect
    config:set("speak", false)
  else
    config:set("speak", true)
  end
end, "Mute or unmute")

return {
  name = "Coromon Access",
  description = "Speaks the game's dialog, battle text, choices and popups, with keys for squad, place and gold.",
  author = "Sightless Coders",
  version = "v0.1",
}
