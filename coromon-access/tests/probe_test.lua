-- Offline test for probe.lua: a stand-in screen, a stand-in file writer.
local root = (arg and arg[1] or "."):gsub("/$", "")
package.path = root .. "/coromon_access/?.lua;" .. root .. "/?.lua;" .. package.path

local written = {}
chalchiu = { write_mod_file = function(mod, name, text) written[#written + 1] = { mod = mod, name = name, text = text }; return true end }
log = { error = function(msg) error("log.error: " .. tostring(msg)) end }

local probe = require("probe")

local screen = {
  screenName = "titleScreen",
  label = "New game",
  nested = { text = "Continue", deeper = { caption = "Settings" } },
  count = 3,
  onPress = function() end,
}
local text = probe.report(screen, "Title screen")
assert(#written == 1, "one file written")
assert(written[1].name == "ui-probe.txt", "file is ui-probe.txt")
assert(text:find("label (string) = New game", 1, true), "reads a plain text field")
assert(text:find("nested.deeper: caption (string) = Settings", 1, true), "walks nested tables")
assert(text:find("onPress (function)", 1, true), "lists methods")
print("probe test ok: " .. #text .. " bytes")
