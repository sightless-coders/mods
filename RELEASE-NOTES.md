# Umineko access 0.13 (test build)

One change from 0.12: the name line is recognised by its bracket, not by ending in Japanese.

## What 0.12 got wrong

0.12 counted every comment that ended in a Japanese character as a speaker marker. The vanilla script
is full of those - menu labels, section headings, the whole define block - so its counter read 2961 by
the fourth page, and the first twenty-four names it logged were things like 部活用　クイック, 観音開き
and メッセージスピード: club activity quick, double doors, message speed. None of them is a person,
and no line came out named.

The marker is a semicolon and the fullwidth less-than bracket together, the way the script writes
`;＜霧江` for Kyrie. The bracket is what separates a name line from every other Japanese comment in
the file. 0.13 requires it, and a comment without it is ignored before anything else is looked at.

## What that means for the count

The count on each page line now only goes up on a real name line, so it means what it says. A run
that reports 0 for a whole session says the vanilla script has no `;＜` name lines in the story
sections at all - the 07th-Mod patch is what puts them there - and then no build can name anybody
from a vanilla script.

## Checked before publishing

- patch 15 applies clean on ba457e42 in order after 01 through 14
- `A11yBridge.cpp` passes g++ -fsyntax-only against the fork's own headers with zero errors
- a harness on the real code: `;＜霧江` maps to Kyrie; `;メニューの内容` is ignored; `;＜エフェクト`
  is taken as a name line but has no certain English and stays silent; `;＜南條` maps to Nanjo;
  `; ＜ 朱志香` with spaces still maps to Jessica; and the quoted page after them carries the name

## What to send back

`umineko-a11y.jsonl` and `UminekoReader.log` from one session and how long you played, twenty pages
or so. The page lines carry the count, and the first name lines are logged with the English they
turned into.
