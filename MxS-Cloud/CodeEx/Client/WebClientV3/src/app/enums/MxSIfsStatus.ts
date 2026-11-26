export enum MxSIfsStatus {
    NA = 0,
    Unapproved = 1,
    Approved = 2,
    Stale = 3,
}

export const IFS_STATUS_TEXT: { [key: number]: string } = {
    [MxSIfsStatus.NA]: 'NA',
    [MxSIfsStatus.Unapproved]: 'Unapproved',
    [MxSIfsStatus.Approved]: 'Approved',
    [MxSIfsStatus.Stale]: 'Stale',
};

// Circle colors: gray (NA), blue (Unapproved), green (Approved), orange (Stale)
export const IFS_STATUS_COLOR: { [key: number]: string } = {
    [MxSIfsStatus.NA]: '#8c8c8c',
    [MxSIfsStatus.Unapproved]: '#0cc2ff',
    [MxSIfsStatus.Approved]: '#52c41a',
    [MxSIfsStatus.Stale]: '#fa8c16',
};
