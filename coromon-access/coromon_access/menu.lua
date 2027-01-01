-- Speaking the item that is selected in a menu.
--
-- Coromon draws its menus as grid boxes inside a grid view, and moves the selection through that
-- view: trySelectGridBox, selectNearestGridBox, the four selectNext/Previous calls, and insertGridBox
-- when a list is rebuilt. Every grid view the game builds is wrapped here, and after any of those
-- calls the item that now holds the selection is spoken, with its position in the grid.
--
-- 0.4 wrapped classes.modules.navigation.listNavigationBuilder instead, and every menu stayed
-- silent: the game's menus are grid boxes, so that builder is not on their path. Nothing errored,
-- because nothing failed - the code was simply never called. So the path is now named in the log
-- with every line, and a screen that opens without a menu line under it is visible in the log as
-- exactly that, rather than as silence we have to guess about afterwards.
--
-- A real list navigation is still wrapped as a fallback, for any screen that builds one.

local textutil = require("text")

local menu = {}

local lastSaid = ""

-- How many lines each path has spoken, and which path spoke last. screens.lua logs these when a
-- screen opens, so a menu that never speaks is visible.
local counts = { gridbox = 0, list = 0 }
local lastPath = "none"

local function clean(value)
  local ok, line = pcall(textutil.clean, value)
  if ok and type(line) == "string" then
    return line
  end
  return ""
end

-- A short description of something we could not read, for the log: a table's field names are the
-- thing that tells us where its label actually lives.
local function describeValue(value)
  if type(value) ~= "table" then
    return type(value)
  end
  local keys, n = {}, 0
  for key in pairs(value) do
    n = n + 1
    if n <= 8 then
      keys[#keys + 1] = tostring(key)
    end
  end
  return "table{" .. table.concat(keys, ",") .. "}"
end

local function fromObject(object)
  if object == nil then
    return ""
  end
  if type(object) == "string" then
    return clean(object)
  end
  if type(object) ~= "table" then
    return ""
  end
  local direct = clean(object.text)
  if direct ~= "" then
    return direct
  end
  local ok, value = pcall(function() return object:getText() end)
  if ok and value ~= nil then
    local line = clean(value)
    if line ~= "" then
      return line
    end
  end
  ok, value = pcall(function() return object:getLabel() end)
  if ok and value ~= nil then
    local line = clean(value)
    if line ~= "" then
      return line
    end
  end
  for _, field in ipairs({ "label", "caption", "title", "name" }) do
    local line = clean(object[field])
    if line ~= "" then
      return line
    end
  end
  return ""
end

-- The label of a menu item: the item itself, or whatever it wraps.
local function textOf(item)
  if item == nil then
    return ""
  end
  local line = fromObject(item)
  if line ~= "" then
    return line
  end
  for _, field in ipairs({ "object", "data", "item", "entry", "button", "displayObject", "group", "parentGroup" }) do
    local ok, inner = pcall(function() return item[field] end)
    if ok then
      line = fromObject(inner)
      if line ~= "" then
        return line
      end
    end
  end
  return ""
end

-- Speak one selection. `path` is the mechanism it came through, and it goes in the log beside the
-- line so a tester's log says which path a menu used.
local function saySelection(speech, path, item, index, count)
  local label = textOf(item)
  if label == "" then
    log.info("[menu] " .. path .. ": the selection moved but no label could be read (" .. describeValue(item) .. ")")
    return
  end
  local line = label
  if type(index) == "number" and type(count) == "number" and count > 1 then
    -- The grid view counts from zero and a list navigation counts from one, and the two numbers
    -- tell them apart without guessing: only a list can report its last item as the count itself.
    local position = index
    if index ~= count then
      position = index + 1
    end
    line = label .. ", " .. tostring(position) .. " of " .. tostring(count)
  end
  if line == lastSaid then
    return
  end
  lastSaid = line
  lastPath = path
  counts[path] = (counts[path] or 0) + 1
  log.debug("[menu] " .. path .. ": " .. line)
  speech.say(line, true)
end

---------------------------------------------------------------------------------------------------
-- Grid boxes: the game's menus
---------------------------------------------------------------------------------------------------

-- Read what the view has selected now. Data first: it is the thing the menu was built from, and the
-- box itself is a drawing.
local function selectedFrom(view)
  local ok, data = pcall(function() return view:getSelectedGridBoxData() end)
  if ok and data ~= nil then
    -- Returned even when we cannot read a label from it: the caller logs what it looked like, and
    -- that is how the next log tells us where the label really lives.
    return data
  end
  local okBox, box = pcall(function() return view:getSelectedGridBox() end)
  if okBox and box ~= nil then
    return box
  end
  return nil
end

local function position(view)
  local okIndex, index = pcall(function() return view:getSelectedIndex() end)
  local okCount, count = pcall(function() return view:getAmountOfGridBoxes() end)
  if okIndex and type(index) == "number" and okCount and type(count) == "number" then
    return index, count
  end
  return nil, nil
end

local GRID_MOVES = {
  "trySelectGridBox",
  "selectNearestGridBox",
  "selectPreviousGridBoxX",
  "selectNextGridBoxX",
  "selectPreviousGridBoxY",
  "selectNextGridBoxY",
  "insertGridBox",
  "recreateSelectedGridBox",
  "selectPreviousGridBox",
  "selectNextGridBox",
}

local function wrapView(view, speech)
  if type(view) ~= "table" then
    return 0
  end
  local wrapped = 0
  for _, name in ipairs(GRID_MOVES) do
    if type(view[name]) == "function" then
      local ok = pcall(function()
        detour(view, name, function(original, self, ...)
          local result = original(self, ...)
          local spoken, err = pcall(function()
            local index, count = position(self)
            saySelection(speech, "gridbox", selectedFrom(self), index, count)
          end)
          if not spoken then
            log.error("[menu] gridbox: could not speak the selection: " .. tostring(err))
          end
          return result
        end)
      end)
      if ok then
        wrapped = wrapped + 1
      end
    end
  end
  return wrapped
end

---------------------------------------------------------------------------------------------------
-- List navigations: the fallback
---------------------------------------------------------------------------------------------------

local function announceList(nav, speech)
  local okChild, child = pcall(function() return nav:getCurrentChild() end)
  if not okChild or child == nil then
    return
  end
  local index, count = nil, nil
  local okIndex, value = pcall(function() return nav:getSelectedIndex() end)
  if okIndex then index = value end
  local okCount, total = pcall(function() return nav:getChildCount() end)
  if okCount then count = total end
  saySelection(speech, "list", child, index, count)
end

function menu.wrap(nav, speech)
  if type(nav) ~= "table" then
    return false
  end
  local wrapped = false
  for _, name in ipairs({ "setSelected", "setSelectedIndex", "traverseCyclical", "addAndSetSelected" }) do
    if type(nav[name]) == "function" then
      local ok = pcall(function()
        detour(nav, name, function(original, self, ...)
          local result = original(self, ...)
          local spoken, err = pcall(announceList, self, speech)
          if not spoken then
            log.error("[menu] list: could not speak the selection: " .. tostring(err))
          end
          return result
        end)
      end)
      if ok then
        wrapped = true
      end
    end
  end
  return wrapped
end

---------------------------------------------------------------------------------------------------
-- Installation
---------------------------------------------------------------------------------------------------

function menu.install(speech)
  hooks.add("classes.modules.interface.gridViewBuilder", function(module)
    if type(module) ~= "table" or type(module.new) ~= "function" then
      log.info("[menu] gridViewBuilder is not a module with new, so no grid box menu can be spoken")
      return
    end
    detour(module, "new", function(original, self, ...)
      local view = original(self, ...)
      local ok, wrapped = pcall(wrapView, view, speech)
      if not ok then
        log.error("[menu] could not wrap a grid view: " .. tostring(wrapped))
      elseif wrapped == 0 then
        log.info("[menu] a grid view has no selection functions we know, so it will stay silent")
      else
        log.info("[menu] grid view hooked, " .. tostring(wrapped) .. " selection function(s); its menus will be spoken")
      end
      return view
    end)
  end)

  hooks.add("classes.modules.navigation.listNavigationBuilder", function(module)
    if type(module) ~= "table" or type(module.new) ~= "function" then
      return
    end
    detour(module, "new", function(original, self, ...)
      local nav = original(self, ...)
      local ok, err = pcall(menu.wrap, nav, speech)
      if not ok then
        log.error("[menu] could not wrap a list menu: " .. tostring(err))
      end
      return nav
    end)
  end)
end

-- For the log when a screen opens: which path has spoken, and how often.
function menu.stats()
  return "menu lines: grid box " .. tostring(counts.gridbox or 0) ..
    ", list " .. tostring(counts.list or 0) ..
    ", last path " .. tostring(lastPath)
end

return menu
