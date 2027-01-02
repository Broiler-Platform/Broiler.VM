// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// Date in a local time zone, the dataset JSD-0094 keeps. It is run once for each zone: by Node under TZ,
// by the profile under a composition that states the zone. It writes what every member of Date that
// depends on local time answers - at set instants, on both sides of the changes of the zone's offset,
// at local times a change skips or repeats, and at the ends of the range - and what its twin in UTC
// does, which must not depend on it. It uses no host function and completes with its lines, so Node
// and the profile run the same text.

var lines = [];

function write(name, value) {
  lines.push(name + ' => ' + value);
}

// Local time less UTC at an instant, in milliseconds, read from the getters: getTimezoneOffset is in
// minutes, which an offset from before zones were standard need not be a whole number of.
function offset(time) {
  var date = new Date(time);
  return Date.UTC(date.getFullYear(), date.getMonth(), date.getDate(), date.getHours(), date.getMinutes(),
    date.getSeconds(), date.getMilliseconds()) - time;
}

// Every local getter and rendering, the zone's name apart: see the lines "name" below.
function fields(time) {
  var date = new Date(time);
  return [date.getDay(), date.getFullYear(), date.getMonth(), date.getDate(), date.getHours(), date.getMinutes(),
    date.getSeconds(), date.getMilliseconds(), date.getYear()].join(',') + ' ' +
    date.toString().replace(/ \(.*/, '') + ' ' + date.toTimeString().replace(/ \(.*/, '') + ' ' + date.toDateString();
}

// The getters that are in UTC wherever they run.
function utcFields(time) {
  var date = new Date(time);
  return [date.getUTCDay(), date.getUTCFullYear(), date.getUTCMonth(), date.getUTCDate(), date.getUTCHours(), date.getUTCMinutes(),
    date.getUTCSeconds(), date.getUTCMilliseconds()].join(',') + ' ' + date.toUTCString();
}

// ---- set instants: a multiplicative generator, so that the program is its own list ----

var seed = 20270101;

function between(from, to) {
  seed = seed * 48271 % 2147483647;
  return from + Math.floor(seed / 2147483647 * (to - from));
}

for (var i = 0; i < 24; i++) {
  var year = [1850, 1930, 1970, 1995, 2010, 2027, 2060, 2400][i % 8];
  var instant = between(Date.UTC(year, 0), Date.UTC(year + 15, 0));
  write('at ' + instant, fields(instant));
  write('utc at ' + instant, utcFields(instant));
}

// ---- the changes of the offset: each to the millisecond, by halving the five days it lies in ----

var changes = [];
var step = 5 * 864e5;
var last = offset(Date.UTC(1880, 0));

for (var time = Date.UTC(1880, 0); time < Date.UTC(2040, 0); time += step) {
  if (offset(time + step) !== last) {
    var low = time;
    var high = time + step;

    while (high - low > 1) {
      var middle = Math.floor((low + high) / 2);
      if (offset(middle) === last) { low = middle; } else { high = middle; }
    }

    changes.push(high);
    last = offset(time + step);
  }
}

write('changes', changes.length + ': ' + changes.slice(0, 3).join(' ') + ' .. ' + changes.slice(-3).join(' '));

// What a local time near a change is read as, in seconds after it: by the constructor, by a parse of both
// forms, by the textual form without a zone, and by setters that walk to it from a day before and a day after.
// The last two start from the instant that far from the change: setting a field to what it is moves a date in
// the second of two repeated hours to the first.
function around(change, minutes) {
  var local = new Date(change + offset(change - 1) + minutes * 6e4);
  var year = local.getUTCFullYear();
  var month = local.getUTCMonth();
  var day = local.getUTCDate();
  var hour = local.getUTCHours();
  var minute = local.getUTCMinutes();
  var second = local.getUTCSeconds();
  var before = new Date(change - 864e5);
  var after = new Date(change + 864e5);
  var back = new Date(change + 36e5 * 3);

  before.setFullYear(year, month, day);
  before.setHours(hour, minute, second, 0);
  after.setHours(0, 0, 0, 0);
  after.setDate(day);
  after.setMonth(month);
  after.setSeconds(second);
  after.setMinutes(minute);
  after.setHours(hour);
  back.setMinutes(back.getMinutes() - 180 + minutes);
  back.setMilliseconds(250);
  var instant = new Date(change + minutes * 6e4);
  var earlier = new Date(change + minutes * 6e4);
  instant.setMilliseconds(instant.getMilliseconds());
  earlier.setYear(99);

  return [
    new Date(year, month, day, hour, minute, second).getTime(),
    Date.parse(local.toISOString().slice(0, 19)),
    new Date(local.toUTCString().slice(0, -4)).getTime(),
    before.getTime(),
    after.getTime(),
    back.getTime(),
    instant.getTime(),
    earlier.getTime(),
  ].map(function (read) { return (read - change) / 1000; }).join(' ');
}

// What each setter in UTC makes of an instant shortly after a change, given its first argument alone, in seconds
// after the change. Ten minutes after the clocks went back is a time of day that was there before.
function utcSetters(change) {
  return [['setUTCFullYear', 2001], ['setUTCMonth', 3], ['setUTCDate', 9], ['setUTCHours', 1], ['setUTCMinutes', 2], ['setUTCSeconds', 3],
    ['setUTCMilliseconds', 250]].map(function (setter) {
    return (new Date(change + 6e5)[setter[0]](setter[1]) - change) / 1000;
  }).join(' ');
}

for (var at = 0; at < changes.length; at += at < 2 || at >= changes.length - 4 ? 1 : Math.ceil((changes.length - 6) / 5)) {
  var change = changes[at];
  write('before ' + change, fields(change - 1));
  write('from ' + change, fields(change));
  write('utc setters ' + change, utcSetters(change));

  [-150, -61, -30, 0, 29, 90, 1500].forEach(function (minutes) {
    write('around ' + change + ' ' + minutes, around(change, minutes));
  });
}

// ---- getTimezoneOffset as it is, and the zone's name in parentheses ----

[Date.UTC(1885, 5), Date.UTC(1950, 0), Date.UTC(1971, 6), Date.UTC(2010, 0), Date.UTC(2010, 6)].forEach(function (moment) {
  write('offset ' + new Date(moment).toISOString().slice(0, 10), new Date(moment).getTimezoneOffset());
});

[Date.UTC(1965, 2), Date.UTC(1971, 6), Date.UTC(1985, 6), Date.UTC(2010, 0), Date.UTC(2010, 6), Date.UTC(2026, 0), Date.UTC(2026, 6)].forEach(function (moment) {
  var date = new Date(moment);
  write('name ' + date.toISOString().slice(0, 10), [date.toString(), date.toTimeString()].map(function (text) { return /\(.*\)/.exec(text); }).join(' '));
});

// Called as a function, Date is the present rendered: what new Date() says within the same second.
function calledAsAFunction() {
  for (var attempt = 0; attempt < 5; attempt++) {
    var before = new Date().toString();
    var called = Date();

    if (new Date().toString() === before) {
      return called === before;
    }
  }
}

write('called', calledAsAFunction());

// ---- the ends of the range, which local time may lie beyond, and the invalid date ----

[8.64e15, -8.64e15, 8.64e15 - 36e5 * 20, -8.64e15 + 36e5 * 20].forEach(function (end) {
  write('end ' + end, fields(end));
});

write('limits', [new Date(275760, 8, 13), new Date(275760, 8, 12, 9), new Date(275760, 8, 14), new Date(-271821, 3, 20),
  new Date(-271821, 3, 19, 9), new Date(-271821, 3, 21), new Date(1e300, 0), new Date(2020, 0, 1, 1e18)].map(Number).join(' '));
write('invalid', [new Date(NaN).getHours(), new Date(NaN).getTimezoneOffset(), new Date(NaN).setHours(1),
  new Date(NaN).setMonth(1), new Date(NaN).setFullYear(2020), new Date(NaN).setFullYear(2020, 6, 1),
  new Date(NaN).setYear(99), new Date(NaN).toString(), new Date(NaN).toTimeString()].join(' '));

// ---- what the constructor and a parse take for local time and what they do not ----

write('constructed', [new Date(99, 0), new Date(100, 0, 1), new Date(2020, 12), new Date(2020, 0, 0), new Date(2020, 5.9, 1.9, 1.9),
  new Date(2020, 1, 30, 25, 61, 61, 1001), Date.UTC(2020, 5, 1), new Date(new Date(2020, 5))].map(Number).join(' '));
write('parsed', ['2027-07-01', '2027-07-01T00:00', '2027-07-01T00:00Z', '2027-07-01T00:00:00+05:30', '2027-01', '2027',
  '2027-07-01T24:00', '+002027-07-01T00:00:00.123', '-000001-07-01T00:00:00', 'Thu Jul 01 2027 09:08:07 GMT-0330',
  new Date(2027, 6, 1, 9, 8, 7).toString(), new Date(2027, 6, 1).toDateString()].map(Date.parse).join(' '));

// ---- a text that names a zone is read in that one: mail, feeds and many servers write theirs so ----

['Fri, 01 Jan 2027 12:00:00 +0000', 'Fri, 01 Jan 2027 12:00:00 -0500', 'Wed Oct 10 20:19:24 +0530 2018', '1 Jan 2027 12:00 +01',
  '1 Jan 2027 12:00 -5', 'Fri, 01 Jan 2027 12:00:00 +0000 (UTC)', 'Fri, 01 Jan 2027 12:00:00 Z', '1 Jan 2027 UT',
  'Fri, 01 Jan 2027 12:00:00 gmt', 'Jan 1, 2027 12:00:00 EST', 'Jul 1, 2027 12:00:00 edt', 'Jan 1, 2027 12:00:00 CST',
  'Jul 1, 2027 12:00:00 CDT', 'Jan 1, 2027 12:00:00 MST', 'Jul 1, 2027 12:00:00 MDT', 'Jan 1, 2027 12:00:00 PST',
  'Jul 1, 2027 12:00:00 PDT'].forEach(function (text) {
  write('text ' + text, new Date(text).toISOString());
});

// ---- every other text is read as browsers read it (JSC-367): in local time where it names no zone, or as no date ----

['Dec 25, 1995 1:30 PM', 'Dec 25, 1995 12:30 am', 'Dec 25, 1995 12:30 PM', 'Dec 25, 1995 13:30 PM', '1/2/2020, 1:30:00\u202fPM',
  '2020/01/02', '2020/01/02 10:20', '01/02/2020', '2020-1-2', '2020-01-02 10:20:30', '2 January 2020 10:20', 'January 2020', 'Jul 5', '5 Jul 49',
  '5 Jul 50', ' 2020-07-02', '2020-07-02 10:20:30.5', '2020-02-30', '2 Jul 2020 10:20 (nobody reads this)', 'Fri, 01 Jan 2027 12:00:00 GMT +0100',
  'Fri, 01 Jan 2027 12:00:00 +01:00', 'Fri, 01 Jan 2027 12:00:00Z', '2020-07-02T10:20:30+0100', '2020-07-02T10:20:30.5Z', '2020-07-02 10:20 PST',
  'Jan 1 2027 12:00:00 CET', 'Jan 1 2027 12:00:00 tomorrow', '13/1/2020', '12:00:00Z', '20200102', 'nonsense', ''].forEach(function (text) {
  // U+202F goes by its name, for the check takes it and its escape for a blank in what Node wrote (JSD-0095).
  write('text ' + JSON.stringify(text).replace('\u202f', '<U+202F>'), Date.parse(text) + ' ' + Number(new Date(text)));
});

// ---- and the same zone wherever a format is given none ----

var shown = new Date(2027, 6, 1, 23, 8, 7);
write('shown', [shown.toLocaleString('en-US', { hourCycle: 'h23' }), shown.toLocaleDateString('en-US'),
  shown.toLocaleTimeString('en-US', { hourCycle: 'h23' }),
  new Intl.DateTimeFormat('en-US', { dateStyle: 'short', timeStyle: 'medium', hourCycle: 'h23' }).format(shown),
  new Intl.DateTimeFormat('en-US', { dateStyle: 'short', timeStyle: 'medium', hourCycle: 'h23', timeZone: 'UTC' }).format(shown),
  new Intl.DateTimeFormat('en-US', { dateStyle: 'short' }).formatRange(shown, new Date(+shown + 36e5))].join(' | '));

lines.join('\n');
