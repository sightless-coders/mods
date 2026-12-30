-- Speaking the item that is selected in a list menu.
--
-- Coromon draws its menus as lists of navigation children: the title screen's options, the pause
-- menu, and the settings screen every mod's settings appear on. The list is built by the game's
-- listNavigationBuilder, and the selection moves through setSelected / setSelectedIndex /
-- traverseCyclical. Nothing in the game says which item is selected, so a player on speech hears the
-- screen's name and then nothing at all - which is what the first tester reported on 0.3.
--
-- Every list navigation the game builds is wrapped here, and the label of the child that has just
-- taken the selection is spoken, with its position in the list. The label is read defensively: a
-- child may carry its text in a text object, in a field, or behind a getter, and a child we cannot
-- read says nothing rather than inventing something.

local textutil = require("text")

local menu = {}

local lastSaid = ""

local function clean(value)
  local ok, line = pcall(textutil.clean, value)
  if ok and type(line) == "string" then
    return line
  end
  return ""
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
  for _, field in ipairs({ "label", "caption", "title", "name" }) do
    local line = clean(object[field])
    if line ~= "" then
      return line
    end
  end
  return ""
end

-- The label of one navigation child.
local function textOf(child)
  if child == nil then
    return ""
  end
  local line = fromObject(child)
  if line ~= "" then
    return line
  end
  -- A child often wraps the object it draws.
  for _, field in ipairs({ "object", "target", "button", "displayObject", "group", "parentGroup" }) do
    local ok, inner = pcall(function() return child[field] end)
    if ok then
      line = fromObject(inner)
      if line ~= "" then
        return line
      end
    end
  end
  return ""
end

local function announce(nav, speech)
  local okChild, child = pcall(function() return nav:getCurrentChild() end)
  if not okChild or child == nil then
    return
  end
  local label = textOf(child)
  if label == "" then
    return
  end
  local index, count = nil, nil
  local okIndex, value = pcall(function() return nav:getSelectedIndex() end)
  if okIndex then index = value end
  local okCount, total = pcall(function() return nav:getChildCount() end)
  if okCount then count = total end
  local line = label
  if index ~= nil and count ~= nil and count > 1 then
    line = label .. ", " .. tostring(index) .. " of " .. tostring(count)
  end
  if line == lastSaid then
    return
  end
  lastSaid = line
  speech.say(line, true)
end

-- Wrap one list navigation so every move of the selection speaks.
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
          local spoken, err = pcall(announce, self, speech)
          if not spoken then
            log.error("could not speak a menu item: " .. tostring(err))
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

function menu.install(speech)
  hooks.add("classes.modules.navigation.listNavigationBuilder", function(module)
    if type(module) ~= "table" or type(module.new) ~= "function" then
      return
    end
    detour(module, "new", function(original, ...)
      local nav = original(...)
      local ok, err = pcall(menu.wrap, nav, speech)
      if not ok then
        log.error("could not wrap a menu: " .. tostring(err))
      end
      return nav
    end)
  end)
end

return menu
