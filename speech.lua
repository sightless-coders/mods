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
local warned = false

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

  local ok = false
  if chalchiu and chalchiu.write_mod_file then
    ok = chalchiu.write_mod_file(MOD_ID, FILE_NAME, table.concat(out, "\n") .. "\n")
  end
  if not ok and not warned then
    warned = true
    log.error("could not write " .. FILE_NAME .. ". Is the mod folder named " .. MOD_ID .. "?")
  end
end

-- Write the file at load, so the companion can find it before anything is said.
function speech.start()
  speech.flush()
end

function speech.repeatLast()
  if last == "" then
    speech.say("Nothing has been said yet.", true)
  else
    speech.say(last, true)
  end
end

return speech
