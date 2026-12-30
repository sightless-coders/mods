-- Saying which screen just opened.
--
-- Coromon has no sound of its own for "you are now in the bag"; a blind player who presses a key and
-- lands somewhere new has no way to know where. Each screen module below is hooked once, and its
-- name is said when it opens. The module names are from the game reference for Coromon 1.5.4.
--
-- The named list is the front door, the pause menu and the world map. Anything else the game's menu
-- builder opens is named too, from the game's own internal name for the screen, so a screen we have
-- never heard of is still not silent.

local textutil = require("text")
local probe = require("probe")

local screens = {
  { module = "classes.interface.screens.titleScreen", name = "Title screen" },
  { module = "classes.interface.screens.createCharacterScreen", name = "Create character" },
  { module = "classes.interface.screens.SaveslotClustersScreen", name = "Save slots" },
  { module = "classes.interface.screens.worldMapScreen", name = "World map" },
  { module = "classes.interface.screens.itemScreen", name = "Items" },
  { module = "classes.interface.screens.logbookScreen", name = "Logbook" },
  { module = "classes.interface.screens.milestoneScreen", name = "Milestones" },
  { module = "classes.interface.screens.monsterDatabaseScreen", name = "Monster database" },
  { module = "classes.interface.screens.monsterStorageScreen", name = "Monster storage" },
  { module = "classes.interface.screens.monsterSummaryScreen", name = "Monster summary" },
  { module = "classes.interface.screens.SquadScreen", name = "Squad" },
  { module = "classes.interface.screens.skillSelectScreen", name = "Skill select" },
  { module = "classes.interface.screens.settingsScreen", name = "Settings" },
  { module = "classes.interface.screens.fruitDroneScreen", name = "Fruit drone" },
  { module = "classes.interface.screens.BattleDomeScreen", name = "Battle Dome" },
  { module = "classes.interface.screens.CustomDifficultyScreen", name = "Custom difficulty" },
  { module = "classes.interface.screens.MonsterSpriteSkinMilestoneScreen", name = "Sprite skin milestones" },
  { module = "classes.interface.screens.IAPShopScreen", name = "Shop" },
  { module = "classes.interface.screens.IAPShopProductScreen", name = "Shop item" },
  { module = "classes.interface.screens.GetFullGameScreen", name = "Full game" },
  { module = "classes.interface.screens.OnlineMenuScreen", name = "Online menu" },
  { module = "classes.interface.screens.OnlineMatchmakingScreen", name = "Online matchmaking" },
  { module = "classes.interface.screens.OnlineSelectSquadScreen", name = "Online squad select" },
  { module = "classes.interface.screens.OnlineSelectMonsterOrderScreen", name = "Online monster order" },
  { module = "classes.interface.screens.OnlineAvatarScreen", name = "Online avatar" },
  { module = "classes.interface.screens.OnlineStyleScreen", name = "Online style" },
  { module = "classes.interface.screens.RogueCharacterScreen", name = "Rogue character" },
  { module = "classes.interface.screens.RogueBudgetAllocationScreen", name = "Rogue budget" },
  { module = "classes.interface.screens.RogueStartExpeditionScreen", name = "Rogue expedition" },
}

local current = ""

-- Names we already say well, so the menu builder does not say them again in its own spelling.
local known = {}
for i = 1, #screens do
  known[screens[i].name:lower():gsub("[^%a%d]", "")] = true
end

-- The game's internal screen names are written for code, not for ears: monsterStorage, pause_menu.
-- Tidied into words before they are said.
local function tidyScreenName(raw)
  if type(raw) ~= "string" or raw == "" then
    return ""
  end
  local spaced = raw:gsub("_", " "):gsub("(%l)(%u)", "%1 %2")
  return textutil.clean(spaced)
end

local probeOn = false

-- The probe build turns this on so a tester needs to do nothing; normal builds leave it off.
function screens.setProbe(on)
  probeOn = on and true or false
end

function screens.current()
  return current
end

function screens.install(speech)
  for i = 1, #screens do
    local entry = screens[i]
    local name = entry.name
    hooks.add(entry.module, function(module)
      if type(module) ~= "table" or type(module.new) ~= "function" then
        return
      end
      detour(module, "new", function(original, self, ...)
        current = name
        local ok, err = pcall(speech.say, name, true)
        if not ok then
          log.error("could not say the screen name: " .. tostring(err))
        end
        local instance = original(self, ...)
        if probeOn then
          local probed, perr = pcall(probe.report, instance, name)
          if not probed then
            log.error("could not report the screen: " .. tostring(perr))
          end
        end
        return instance
      end)
    end)
  end

  -- The pause menu is not one of the screens above; it is its own object, and it is the menu a
  -- player opens most.
  hooks.add("classes.interface.pauseMenu", function(module)
    if type(module) ~= "table" or type(module.createInstance) ~= "function" then
      return
    end
    detour(module, "createInstance", function(original, self, ...)
      current = "Pause menu"
      local ok, err = pcall(speech.say, "Pause menu", true)
      if not ok then
        log.error("could not say the pause menu: " .. tostring(err))
      end
      return original(self, ...)
    end)
  end)

  -- Everything else the menu builder opens, by the game's own name for it.
  hooks.add("classes.modules.interface.menuBuilder", function(module)
    if type(module) ~= "table" or type(module.showScreen) ~= "function" then
      return
    end
    detour(module, "showScreen", function(original, self, screenName, ...)
      local ok, err = pcall(function()
        local name = tidyScreenName(screenName)
        if name == "" or known[name:lower():gsub("[^%a%d]", "")] then
          return
        end
        current = name
        speech.say(name, true)
      end)
      if not ok then
        log.error("could not say the screen name: " .. tostring(err))
      end
      return original(self, screenName, ...)
    end)
  end)
end

return screens
