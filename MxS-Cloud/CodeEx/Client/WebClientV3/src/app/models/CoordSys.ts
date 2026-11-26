export class Location {
    LocationName: string;
    Zones: Zone[];
}

export class Region {
    RegionName: string;
    Locations: Location[];
}

export class Zone {
    ID: string;
    ZoneName: string;
    EPSGCode: string;

    constructor(zoneId?: string) {
        this.ID = zoneId || '';
        this.ZoneName = '';
        this.EPSGCode = '';            
    }
}

