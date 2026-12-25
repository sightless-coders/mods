-- Saying which screen just opened.
--
-- Coromon has no sound of its own for "you are now in the bag"; a blind player who presses a key and
-- lands somewhere new has no way to know where. Each screen module below is hooked once, and its
-- name is said when it opens. The module names are from the game reference for Coromon 1.5.4.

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
        return original(self, ...)
      end)
    end)
  end
end

return screens
