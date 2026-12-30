-- Offline test for menu.lua: a stand-in list navigation and a stand-in speech sink.
-- Run it from the mod folder:  lua5.1 tests/menu_test.lua .
local root = (arg and arg[1] or "."):gsub("/$", "")
package.path = root .. "/coromon_access/?.lua;" .. root .. "/?.lua;" .. package.path

local said = {}
local speech = { say = function(line, _interrupt) said[#said + 1] = line end }

local hookFns = {}
hooks = { add = function(name, fn) hookFns[#hookFns + 1] = { name = name, fn = fn } end }
log = { error = function(msg) error("log.error: " .. tostring(msg)) end }

function detour(tbl, name, wrapper)
  local original = tbl[name]
  tbl[name] = function(...) return wrapper(original, ...) end
  return function() tbl[name] = original end
end

local menu = require("menu")
menu.install(speech)

local builder = { new = function(_parent)
  local nav = {
    children = { { text = "New game" }, { text = "Continue" }, { object = { text = "Settings" } } },
    index = 1,
  }
  function nav:getCurrentChild() return self.children[self.index] end
  function nav:getSelectedIndex() return self.index end
  function nav:getChildCount() return #self.children end
  function nav:setSelectedIndex(i) self.index = i end
  function nav:setSelected(child)
    for i, c in ipairs(self.children) do if c == child then self.index = i end end
  end
  return nav
end }

assert(#hookFns == 1, "menu.install registered a hook")
hookFns[1].fn(builder)
local nav = builder.new(nil)

nav:setSelectedIndex(2)
nav:setSelectedIndex(3)
nav:setSelectedIndex(3)          -- the same item again must not be repeated
nav:setSelectedIndex(1)

local expected = { "Continue, 2 of 3", "Settings, 3 of 3", "New game, 1 of 3" }
for i = 1, #expected do
  if said[i] ~= expected[i] then
    print("FAIL: expected '" .. expected[i] .. "', got '" .. tostring(said[i]) .. "'")
    os.exit(1)
  end
end
assert(#said == #expected, "no extra lines, got " .. #said)
print("menu test ok: " .. #said .. " lines")
