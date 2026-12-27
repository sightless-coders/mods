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

local speech = {}

local seq = 0
local records = {}
local muted = false
local last = ""
local writes = 0
local failures = 0

local function oneLine(value)
  return (tostring(value):gsub("[\r\n\t]+", " "))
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
  return "mods/" .. MOD_ID .. "/" .. FILE_NAME
end

function speech.say(value, interrupt)
  local line = oneLine(value)
  if line == "" then
    return
  end
  last = line
  if muted then
    return
  end

  seq = seq + 1
  records[#records + 1] = { seq = seq, interrupt = interrupt and 1 or 0, text = line }
  while #records > KEEP do
    table.remove(records, 1)
  end

  speech.flush()
end

function speech.flush()
  local out = { "#coromon-access 1" }
  for i = 1, #records do
    out[#out + 1] = records[i].seq .. "\t" .. records[i].interrupt .. "\t" .. records[i].text
  end

  local body = table.concat(out, "\n") .. "\n"
  local ok = false
  if chalchiu and chalchiu.write_mod_file then
    ok = chalchiu.write_mod_file(MOD_ID, FILE_NAME, body)
  end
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
  if seq % 25 == 0 then
    log.info(speech.stats())
  end
end

function speech.repeatLast()
  if last == "" then
    speech.say("Nothing has been said yet.", true)
  else
    speech.say(last, true)
  end
end

return speech
