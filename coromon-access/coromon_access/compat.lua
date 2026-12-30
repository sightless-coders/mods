-- MessageToast for game versions that do not have it.
--
-- Coromon 1.4.x has no classes.interface.overlays.MessageToast, and chalchiu's own Mod Info and the
-- trainer require it with no guard. On 1.4.x that require fails, Mod Info's popup module never
-- loads, and the title screen then crashes calling a nil method (mod_info\main_menu.lua:45).
-- Deleting mods\mod_info stops the crash, but it also takes the Mods menu away and drops the mod
-- count from 7 to 6.
--
-- This registers a do-nothing MessageToast as a last-resort loader, only on versions older than
-- 1.5.4, so those mods load again. It draws nothing, because the game on those versions has nothing
-- to draw it with; it just gives the other mods something to call. Coromon Access still speaks the
-- text, because our own hook wraps showAndHide on whatever table ends up loaded.

local compat = {}

local MODULE = "classes.interface.overlays.MessageToast"
local FIRST_VERSION_WITH_TOAST = { 1, 5, 4 }

local function versionNumbers()
  local ok, raw = pcall(function() return system.getInfo("appVersionString") end)
  if not ok or type(raw) ~= "string" then
    return nil
  end
  local parts = {}
  for piece in raw:gmatch("%d+") do
    parts[#parts + 1] = tonumber(piece)
  end
  if #parts < 2 then
    return nil
  end
  return parts
end

local function olderThan(parts, wanted)
  for i = 1, #wanted do
    local a, b = parts[i] or 0, wanted[i]
    if a ~= b then
      return a < b
    end
  end
  return false
end

-- Returns true when the fallback was registered.
function compat.installToastFallback()
  if package.loaded[MODULE] ~= nil then
    return false -- the game has it, and something already loaded it
  end

  local parts = versionNumbers()
  if not parts then
    return false -- version unknown: leave the game's own loader alone
  end
  if not olderThan(parts, FIRST_VERSION_WITH_TOAST) then
    return false -- this version has the real thing; do not shadow it
  end

  local loaders = package.loaders or package.searchers
  if type(loaders) ~= "table" then
    return false
  end

  local fallback = {
    showAndHide = function(self, value, options) return nil end,
    new = function(self, value, options) return nil end,
  }

  -- Appended, so every real searcher is asked first: on a version that has the module, the game's
  -- own copy is what loads, and this is never reached.
  loaders[#loaders + 1] = function(name)
    if name ~= MODULE then
      return nil
    end
    return function() return fallback end
  end

  log.warn("this game version has no " .. MODULE .. "; a do-nothing one is registered so the other mods load")
  return true
end

return compat
