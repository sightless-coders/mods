-- Turning what the game hands us into something worth hearing.

local text = {}

-- Some of what the game passes is not a string: a page can be a small table holding the text.
local function asString(value)
  local kind = type(value)
  if kind == "string" then
    return value
  end
  if kind == "number" then
    return tostring(value)
  end
  if kind == "table" then
    for _, key in ipairs({ "text", "label", "string", "name", "title" }) do
      if type(value[key]) == "string" then
        return value[key]
      end
    end
  end
  return ""
end

-- Coromon writes markup such as <c>..</c> into its strings; nobody wants to hear it.
function text.clean(value)
  if value == nil then
    return ""
  end
  local s = asString(value)
  s = s:gsub("<[^<>]->", " ")
  s = s:gsub("%s+", " ")
  s = s:gsub("^%s+", "")
  s = s:gsub("%s+$", "")
  return s
end

-- addText takes a string or a table of strings (one per page).
function text.pages(value)
  local list = {}
  if type(value) == "table" then
    for i = 1, #value do
      local line = text.clean(value[i])
      if line ~= "" then
        list[#list + 1] = line
      end
    end
  else
    local line = text.clean(value)
    if line ~= "" then
      list[1] = line
    end
  end
  return list
end

-- Answers are plain strings in most dialogs and tables in a few.
function text.answerLabel(answer)
  if type(answer) == "table" and answer[1] ~= nil then
    return text.clean(answer[1])
  end
  return text.clean(answer)
end

return text
