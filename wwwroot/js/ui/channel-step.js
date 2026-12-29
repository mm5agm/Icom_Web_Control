// Which of the radio's programmed channels the M.CH keys go to next.

export const CHANNELS_PER_BANK = 99;

/** The bank (1 = A) a channel number is in. Channel 100 is B-01. */
export const bankOf = channel => Math.floor((channel - 1) / CHANNELS_PER_BANK) + 1;

/**
 * The next programmed channel up (dir > 0) or down from `at`, going round at
 * the ends. With a bank, only that bank's channels count. null when there are none.
 */
export function nextChannel(used, at, dir, bank = 0) {
    const list = bank ? used.filter(c => bankOf(c.channel) === bank) : used;
    if (!list.length) return null;
    return dir > 0
        ? list.find(c => c.channel > at) ?? list[0]
        : list.findLast(c => c.channel < at) ?? list[list.length - 1];
}

/**
 * The channels a radio's own memory scan can be on, from its frequency. Those
 * the scan visits come first: marked SEL (select), and in the bank. A test that
 * leaves none is dropped, as the marks and the bank may have been changed on
 * the radio since IWC read them.
 */
export function channelsAt(used, hz, { select = false, bank = 0 } = {}) {
    let list = hz > 0 ? (used ?? []).filter(c => c.frequencyHz === hz) : [];
    const keep = test => { const some = list.filter(test); if (some.length) list = some; };
    if (select) keep(c => c.selected);
    if (bank) keep(c => bankOf(c.channel) === bank);
    return list;
}
