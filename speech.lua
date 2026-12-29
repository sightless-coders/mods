-- Speech output for Coromon Access.
--
-- Coromon's Lua cannot call Tolk or SAPI itself, so every line goes to speech.txt in this mod's
-- folder and the companion (companion/coromon-access.ps1) speaks it through the screen reader.
--
-- File format, one record per line:
--   #coromon-access 1
--   <seq>	<interrupt 0|1>	<text>
--
-- The companion remembers the highest seq it has spoken and speaks anything newer, so a missed
-- poll catches up instead of dropping a line. The whole file is rewritten on every line, and only
-- the last KEEP records are kept, so it never grows.

local MOD_ID = "coromon_access"
local FILE_NAME = "speech.txt"
local KEEP = 40
-- Two hooks can notice the same thing at the same moment (a screen opened by the menu builder and
-- the screen's own new). Saying it twice is worse than saying it once, so an identical line inside
-- this window is dropped. Repeats the player asks for (F1) go through speech.repeatLast instead.
local DUPLICATE_WINDOW = 0.8

local speech = {}

local seq = 0
local records = {}
local muted = false
local last = ""
local writes = 0
local failures = 0
local writtenTo = MOD_ID
local lastSpoken = ""
local lastSpokenAt = -1

local function oneLine(value)
  return (tostring(value):gsub("[\r\n\t]+", " "))
end

local function timer()
  local ok, ms = pcall(function() return system.getTimer() end)
  if ok and type(ms) == "number" then
    return ms / 1000
  end
  return 0
end

-- Our own folder name, asked of the loader. The folder has to be called coromon_access for the
-- loader to find the mod, but if someone renames it after unzipping, this is how we still write.
local function ownId()
  local ok, list = pcall(function() return chalchiu.mods() end)
  if not ok or type(list) ~= "table" then
    return nil
  end
  for i = 1, #list do
    local entry = list[i]
    local okName, name = pcall(function() return entry.name end)
    if okName and name == "Coromon Access" then
      local okId, id = pcall(function() return entry.id end)
      if okId and type(id) == "string" and id ~= "" then
        return id
      end
    end
  end
  return nil
end

function speech.setMuted(value)
  muted = value and true or false
end

function speech.isMuted()
  return muted
end

function speech.lastLine()
  return last
end

-- Where the lines go, for the log: the companion reads the same file.
function speech.filePath()
  return "mods/" .. writtenTo .. "/" .. FILE_NAME
end

function speech.say(value, interrupt, force)
  local line = oneLine(value)
  if line == "" then
    return
  end
  last = line
  if muted then
    return
  end
  if not force then
    local now = timer()
    if line == lastSpoken and (now - lastSpokenAt) < DUPLICATE_WINDOW then
      return
    end
    lastSpoken = line
    lastSpokenAt = now
  else
    lastSpoken = line
    lastSpokenAt = timer()
  end

  seq = seq + 1
  records[#records + 1] = { seq = seq, interrupt = interrupt and 1 or 0, text = line }
  while #records > KEEP do
    table.remove(records, 1)
  end

  speech.flush()
end

local function write(body)
  if not (chalchiu and chalchiu.write_mod_file) then
    return false
  end
  local ok = chalchiu.write_mod_file(writtenTo, FILE_NAME, body)
  if ok then
    return true
  end
  local id = ownId()
  if id and id ~= writtenTo then
    ok = chalchiu.write_mod_file(id, FILE_NAME, body)
    if ok then
      writtenTo = id
      log.warn("the mod folder is called " .. id .. ", not " .. MOD_ID .. "; writing speech there")
    end
  end
  return ok
end

function speech.flush()
  local out = { "#coromon-access 1" }
  for i = 1, #records do
    out[#out + 1] = records[i].seq .. "\t" .. records[i].interrupt .. "\t" .. records[i].text
  end

  local ok = write(table.concat(out, "\n") .. "\n")
  if ok then
    writes = writes + 1
  else
    failures = failures + 1
    -- said once, then occasionally: a tester's log should not fill up with the same line
    if failures == 1 or failures % 50 == 0 then
      log.error("could not write " .. FILE_NAME .. " (" .. failures .. " failure(s)). Is the mod folder named "
        .. MOD_ID .. "?")
    end
  end
  return ok
end

-- What the speech side is doing, for chalchiu.log: the file, how many records it holds, and whether
-- the writes are landing. If a tester hears nothing, this says whether the mod ever wrote anything.
function speech.stats()
  return speech.filePath() .. ": " .. #records .. " record(s) kept, " .. writes .. " write(s), "
    .. failures .. " failure(s)"
end

-- Write the file at load, so the companion can find it before anything is said.
function speech.start()
  speech.flush()
end

function speech.repeatLast()
  if last == "" then
    speech.say("Nothing has been said yet.", true, true)
  else
    speech.say(last, true, true)
  end
end

return speech
