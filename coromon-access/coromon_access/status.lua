-- Answers to the "where am I, how is the squad" keys, read from the game's own state.

local textutil = require("text")

local status = {}

local function value(fn, fallback)
  local ok, result = pcall(fn)
  if ok and result ~= nil then
    return result
  end
  return fallback
end

local function monsterLine(monster)
  local data = value(function() return monster:getMonsterData() end, nil)
  local name = value(function() return data:getName() end, nil)
    or value(function() return monster:getName() end, nil)
    or "Coromon"
  local level = value(function() return monster:getLevel() end, nil)
  local health = value(function() return monster:getHealth() end, nil)
  local maxHealth = value(function() return monster:getMaxHealth() end, nil)
  local fainted = value(function() return monster:isFainted() end, false)

  local parts = { textutil.clean(name) }
  if level ~= nil then
    parts[#parts + 1] = "level " .. tostring(level)
  end
  if fainted then
    parts[#parts + 1] = "fainted"
  elseif health ~= nil and maxHealth ~= nil then
    parts[#parts + 1] = tostring(health) .. " of " .. tostring(maxHealth) .. " health"
  elseif health ~= nil then
    parts[#parts + 1] = tostring(health) .. " health"
  end
  return table.concat(parts, ", ")
end

function status.squad()
  local squad = value(function() return playerMonsters:getSquad() end, nil)
  if type(squad) ~= "table" or #squad == 0 then
    return "No Coromon in the squad."
  end
  local lines = {}
  for i = 1, #squad do
    local ok, line = pcall(monsterLine, squad[i])
    lines[#lines + 1] = ok and line or ("Coromon " .. i)
  end
  return table.concat(lines, ". ")
end

function status.place()
  local location = value(function() return worldHelper:getWorldLocation() end, nil)
  if location == nil then
    return "The place is not known here."
  end
  local name = value(function() return worldLocationUtility:getLocalised(location) end, location)
  return "You are in " .. textutil.clean(name) .. "."
end

function status.gold()
  local gold = value(function() return playerCurrency:getGold() end, nil)
  if gold == nil then
    return "Gold is not readable here."
  end
  return tostring(gold) .. " gold."
end

return status
