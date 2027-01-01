-- Offline test for menu.lua: stand-ins for the game's grid view and its list navigation, and a
-- stand-in speech sink.
-- Run it from the mod folder:  lua5.1 tests/menu_test.lua .
local root = (arg and arg[1] or "."):gsub("/$", "")
package.path = root .. "/coromon_access/?.lua;" .. root .. "/?.lua;" .. package.path

local said = {}
local logged = {}
local speech = { say = function(line, _interrupt) said[#said + 1] = line end }

local hookFns = {}
hooks = { add = function(name, fn) hookFns[name] = fn end }
log = {
  info = function(message) logged[#logged + 1] = message end,
  debug = function(message) logged[#logged + 1] = message end,
  error = function(message) error("log.error: " .. tostring(message)) end,
}

function detour(tbl, name, wrapper)
  local original = tbl[name]
  tbl[name] = function(...) return wrapper(original, ...) end
  return function() tbl[name] = original end
end

local function loggedText()
  return table.concat(logged, "\n")
end

local function fail(message)
  print("FAIL: " .. message)
  os.exit(1)
end

local menu = require("menu")
menu.install(speech)

if not hookFns["classes.modules.interface.gridViewBuilder"] then
  fail("menu.install did not hook the grid view builder")
end
if not hookFns["classes.modules.navigation.listNavigationBuilder"] then
  fail("menu.install did not keep the list navigation fallback")
end

---------------------------------------------------------------------------------------------------
-- The grid box path: what the game's menus actually use
---------------------------------------------------------------------------------------------------

local function makeGrid(data)
  local builder = { new = function(_self, _mode, _options)
    local view = { data = data, index = 1 }
    function view:getSelectedGridBoxData() return self.data[self.index] end
    function view:getSelectedGridBox() return nil end
    function view:getSelectedIndex() return self.index - 1 end -- the game counts from zero
    function view:getAmountOfGridBoxes() return #self.data end
    function view:trySelectGridBox(_x, y) if y then self.index = y end return true end
    function view:selectNextGridBoxY(_instant) self.index = math.min(#self.data, self.index + 1) end
    function view:selectPreviousGridBoxY(_instant) self.index = math.max(1, self.index - 1) end
    return view
  end }
  hookFns["classes.modules.interface.gridViewBuilder"](builder)
  return builder
end

local grid = makeGrid({ { text = "New game" }, { text = "Continue" }, { text = "Settings" } })
local view = grid:new("list", {})
if not loggedText():find("grid view hooked", 1, true) then
  fail("the log does not say the grid view was hooked, got: " .. loggedText())
end

view:selectNextGridBoxY()
view:selectNextGridBoxY()
view:selectNextGridBoxY() -- the same item again must not be repeated
view:selectPreviousGridBoxY()

local expected = { "Continue, 2 of 3", "Settings, 3 of 3", "Continue, 2 of 3" }
for i = 1, #expected do
  if said[i] ~= expected[i] then
    fail("grid box: expected '" .. expected[i] .. "', got '" .. tostring(said[i]) .. "'")
  end
end
if #said ~= #expected then
  fail("grid box: expected " .. #expected .. " lines, got " .. #said)
end
if not loggedText():find("gridbox: Continue, 2 of 3", 1, true) then
  fail("the log does not name the grid box path beside the line it spoke")
end
if not menu.stats():find("grid box 3", 1, true) then
  fail("menu.stats does not count the grid box lines, got: " .. menu.stats())
end

-- A menu whose items carry nothing we can read says so, once, instead of staying quiet.
local opaque = makeGrid({ { kind = "unreadable" }, { kind = "unreadable" } })
local quiet = opaque:new("list", {})
local before = #said
quiet:selectNextGridBoxY()
if #said ~= before then
  fail("a menu item with no label should not be spoken, got '" .. tostring(said[#said]) .. "'")
end
if not loggedText():find("no label could be read", 1, true) then
  fail("a selection we cannot read is not logged")
end
if not loggedText():find("table{kind}", 1, true) then
  fail("the log does not say what the unreadable item looked like")
end

---------------------------------------------------------------------------------------------------
-- The list navigation fallback still works
---------------------------------------------------------------------------------------------------

local listBuilder = { new = function(_self, _parent)
  local nav = {
    children = { { text = "Load slot 1" }, { text = "Load slot 2" } },
    index = 1,
  }
  function nav:getCurrentChild() return self.children[self.index] end
  function nav:getSelectedIndex() return self.index end
  function nav:getChildCount() return #self.children end
  function nav:setSelectedIndex(i) self.index = i end
  return nav
end }
hookFns["classes.modules.navigation.listNavigationBuilder"](listBuilder)
local nav = listBuilder:new(nil)
nav:setSelectedIndex(2)
if said[#said] ~= "Load slot 2, 2 of 2" then
  fail("list fallback: expected 'Load slot 2, 2 of 2', got '" .. tostring(said[#said]) .. "'")
end
if not loggedText():find("list: Load slot 2, 2 of 2", 1, true) then
  fail("the log does not name the list path beside the line it spoke")
end

---------------------------------------------------------------------------------------------------
-- A grid view with none of the functions we know is reported, not ignored
---------------------------------------------------------------------------------------------------

local bare = { new = function() return {} end }
hookFns["classes.modules.interface.gridViewBuilder"](bare)
bare:new()
if not loggedText():find("has no selection functions we know", 1, true) then
  fail("a grid view we cannot wrap is not reported in the log")
end

print("menu test ok: " .. #said .. " lines spoken, " .. #logged .. " log lines")
