<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# `Date` in twelve local time zones, checked against Node

This is the dataset decision
[JSD-0094](../../../Broiler.VM.Profile.JavaScript/docs/decisions/0094-the-local-time-zone-a-composition-states.md)
keeps for the time zone a composition states.

- [`localtime.js`](localtime.js) is the program, run once in each zone. It writes what every member of
  `Date` that depends on local time answers: the getters and renderings at 24 instants from 1850 to 2415 and
  at the ends of the range, and around up to eleven changes of the zone's offset what the constructor,
  `Date.parse` and the setters make of local times the change skips, repeats or leaves alone. The members in
  UTC answer at the same instants, and must not depend on the zone; nor may 17 texts that name one of their
  own. Another 32 are dates as pages write them, and texts that are none (JSC-367). Its last line formats one date with no zone named. It uses no host function and completes with its
  lines, so Node and the profile run the same text.
- [`localtime.icu-78.3.txt`](localtime.icu-78.3.txt) is Node's answer in each zone, retained as written, each
  line after the name of its zone. It comes from Node 22.24.0, whose `process.versions` reports ICU 78.3 and
  tzdb 2026e, the release the profile's own tables are compiled from. It was produced on 2027-01-01 by running
  this in the directory:

  ```sh
  for zone in UTC Europe/Berlin America/New_York America/Sao_Paulo America/St_Johns Europe/Dublin Africa/Casablanca Africa/Monrovia Asia/Kathmandu Australia/Lord_Howe Pacific/Apia Antarctica/Troll; do TZ=$zone node -e "process.stdout.write((0,eval)(require('fs').readFileSync('localtime.js','utf8'))+'\n')" | sed "s|^|$zone |"; done > localtime.icu-78.3.txt
  ```

- [`divergences.txt`](divergences.txt) names the 28 of its 2,370 lines on which the profile answers otherwise,
  in three groups, each under its reason: `getTimezoneOffset` before zones were standard (11 lines), and a
  zone's name before CLDR has one, in 1965 (11), or at a later time when it had another than today's (6).

**The zones** are the ones that take an implementation apart. Berlin and New York are the ordinary case, in
either direction from UTC. Dublin's summer time is its standard time, so its saving is negative. Lord Howe's
clocks move by half an hour and Troll's by two. São Paulo's moved at midnight, so that some days began at one
o'clock, and St John's did at a minute past it. Apia had no 30 December 2011. Kathmandu's offset is no whole
half-hour, and Monrovia's was no whole minute until 1972. Morocco changed its standard time in 2018 and again
in 2026.

The slice compiler's check `intl/z1/local-time-matches-node` runs the program under each zone and compares
every line: Node's, or the divergence that replaces it. It reads U+0020 for the U+2009 around the dash of a
range in Node's line ([JSD-0095](../../../Broiler.VM.Profile.JavaScript/docs/decisions/0095-dates-are-written-with-plain-spaces.md)).

**Re-running.** If `localtime.js` changes, or the profile's time zone tables do, the answers are produced again
by the command above, with a Node of the tables' release. The divergences are then produced again from the
check's report, and each reason is checked again.
