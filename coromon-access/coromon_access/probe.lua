-- Reporting what a screen is made of, for when a screen stays silent.
--
-- Written for the case where a menu is still not read after 0.4: rather than guess at another hook,
-- this walks the screen object that was just opened and writes a description of it - the fields that
-- hold text, the children it keeps, the methods it has - to a file the tester sends back.
--
-- It says nothing to the player and changes nothing in the game: it reads the object graph and writes
-- a text file. It runs once per screen, and only while the setting is on.

local probe = {}

local MAX_DEPTH = 3
local MAX_CHILDREN = 40
local MAX_TEXT = 80

local seen = {}

local function clean(value)
  local ok, line = pcall(tostring, value)
  if not ok or type(line) ~= "string" then
    return ""
  end
  line = line:gsub("[\r\n\t]+", " ")
  if #line > MAX_TEXT then
    line = line:sub(1, MAX_TEXT) .. "..."
  end
  return line
end

local function describe(object, depth, lines, path)
  if depth > MAX_DEPTH or type(object) ~= "table" then
    return
  end
  if seen[object] then
    return
  end
  seen[object] = true

  local keys = {}
  for key, value in pairs(object) do
    local kind = type(value)
    if kind == "string" or kind == "number" or kind == "boolean" then
      keys[#keys + 1] = tostring(key) .. " (" .. kind .. ") = " .. clean(value)
    elseif kind == "function" then
      keys[#keys + 1] = tostring(key) .. " (function)"
    elseif kind == "table" then
      keys[#keys + 1] = tostring(key) .. " (table)"
    end
  end
  table.sort(keys)
  lines[#lines + 1] = path .. ": " .. table.concat(keys, "; ")

  local count = 0
  for key, value in pairs(object) do
    if type(value) == "table" and count < MAX_CHILDREN then
      count = count + 1
      describe(value, depth + 1, lines, path .. "." .. tostring(key))
    end
  end
end

-- Write what this screen is made of. Returns the text that was written, or "" if nothing was.
function probe.report(screen, name)
  if type(screen) ~= "table" then
    return ""
  end
  seen = {}
  local lines = { "screen: " .. tostring(name or ""), "time: " .. os.date("%Y-%m-%d %H:%M:%S") }
  describe(screen, 0, lines, "screen")
  local text = table.concat(lines, "\n") .. "\n"
  local ok = false
  if chalchiu and chalchiu.write_mod_file then
    ok = chalchiu.write_mod_file("coromon_access", "ui-probe.txt", text)
  end
  if not ok then
    log.error("could not write ui-probe.txt")
    return ""
  end
  return text
end

return probe
