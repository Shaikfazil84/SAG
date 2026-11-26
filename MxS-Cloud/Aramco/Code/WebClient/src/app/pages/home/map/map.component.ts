import { AfterViewInit, Component, OnInit } from '@angular/core';
import { CommonService } from '../../../services/common.services';
import { CommunicationService } from '../../../services/communication.services';
import * as L from 'leaflet';
import proj4 from 'proj4';
import { MarkerClusterGroup } from 'leaflet.markercluster';

@Component({
  selector: 'app-map',
  imports: [],
  templateUrl: './map.component.html',
  styleUrl: './map.component.less'
})
export class MapComponent implements AfterViewInit, OnInit{



  public mapInstance: any;
  private markerClusterGroup: MarkerClusterGroup | null = null;


  constructor(public _commonService: CommonService, private _communicationService: CommunicationService) {
  }

  private setupGlobalCallbacks(): void {
    (window as any).viewSurveys = (wellboreId: string) => {
      this._commonService.viewWellboreSurveys(wellboreId);
    };
    
    (window as any).viewCharts = (wellboreId: string) => {
      this._commonService.viewWellboreCharts(wellboreId);
    };
    
    (window as any).viewReport = (wellboreId: string) => {
      const rig = this._commonService.filteredWellBoreArr.find(
        r => r.wellboreInfo?.wellboreId?.value === wellboreId
      );
      if (rig) {
        this._commonService.viewWellboreReport(rig);
      }
    };
    
    (window as any).runMSA = (wellboreId: string) => {
      this._communicationService.ProcessWellboreForMSA(wellboreId).subscribe((data: any) => {
        if(data){
          this._commonService.showNotification('success', 'MSA Initiated for '+ wellboreId, '');
        }
        else{
          this._commonService.showNotification('error', 'Failed to Initiate MSA for '+ wellboreId, '');
        }
      });
    };
  }

  ngOnInit(): void {
    this._commonService.isFilterApplied.subscribe(data=>{
      if (this._commonService.selectedDashboardLayout === "Map"  && data ==false)
      {
        this.reinitializeMap()
      }
      else if(this._commonService.selectedDashboardLayout === "Map" && this._commonService.isAutoRefreshEnable){
        this.reinitializeMap()
      }
    })
  }
  ngAfterViewInit(): void {
    this.setupGlobalCallbacks();
    this.initializeMap();
  }

  reinitializeMap(): void {
    if (this.mapInstance) {
      this.mapInstance.eachLayer((layer: any) => {
        this.mapInstance.removeLayer(layer);
      });
      this.mapInstance.off();
      this.mapInstance.remove();
      this.mapInstance = null;
    }

    const mapContainer = document.getElementById('map');
    if (mapContainer && mapContainer.hasChildNodes()) {
      mapContainer.innerHTML = '';
    }

    this.initializeMap();
  }



  initializeMap(): void {
    const initialCenter: L.LatLngExpression = [24.0, 45.0];
    const initialZoom = 6;

    this.mapInstance = L.map('map', {
      center: initialCenter,
      zoom: initialZoom,
      minZoom: 1,
      maxZoom: 15,
      worldCopyJump: true
    });

    this.addTileLayer();
    this.addResetControl(initialCenter, initialZoom);
    this.addMarkers();
  }

  private addTileLayer(): void {
    L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
      opacity: 1,
      zoomOffset: 0,
      maxZoom: 19,
      minZoom: 0,
      // OSM serves no @2x tiles; detectRetina would double tile requests for no gain.
      detectRetina: false,
      noWrap: false,
      attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors',
    }).addTo(this.mapInstance);
  }

  private addResetControl(center: L.LatLngExpression, zoom: number): void {
    const resetControl = L.control({ position: 'topright' });
    resetControl.onAdd = (map) => {
      const div = L.DomUtil.create('div', 'leaflet-bar leaflet-control leaflet-control-custom');
      div.innerHTML = '<button style="background:#34c9eb;padding:5px;border:1px solid #58d8f5;cursor:pointer;">Reset</button>';
      div.onclick = () => map.setView(center, zoom);
      return div;
    };
    resetControl.addTo(this.mapInstance);
  }



  private addMarkers(): void {
    if (!this.mapInstance || !this._commonService.filteredWellBoreArr?.length) return;
    if (this.markerClusterGroup) {
      this.mapInstance.removeLayer(this.markerClusterGroup);
      this.markerClusterGroup.clearLayers();
    }

    this.markerClusterGroup = new MarkerClusterGroup({
      showCoverageOnHover: false,
      maxClusterRadius: 80,
      spiderfyOnMaxZoom: true,
      zoomToBoundsOnClick: true,
      spiderLegPolylineOptions: { weight: 1.5, color: '#333', opacity: 0.7 },
      iconCreateFunction: (cluster) => this.getClusterIcon(cluster),
    });

    this._commonService.filteredWellBoreArr.forEach(rig => {
      const latitude = rig?.wellboreInfo?.latitude?.value;
      const longitude = rig?.wellboreInfo?.longitude?.value;
      if (latitude == null || longitude == null) return;

      const marker = this.createMarker(rig, latitude, longitude);
      this.markerClusterGroup.addLayer(marker);
    });

    this.mapInstance.addLayer(this.markerClusterGroup);
  }


  private getClusterIcon(cluster: any): L.DivIcon {
    let hasAnyAutoRejected = false;
    let hasAnyUserRejected = false;

    cluster.getAllChildMarkers().forEach(marker => {
      const popupContent = marker.getPopup()?.getContent();
      if (!popupContent) return;

      const rigIdMatch = popupContent.match(/Wellbore Id:\s*<\/strong>\s*([^<\n]+)/);
      if (!rigIdMatch || !rigIdMatch[1]) return;

      const rigId = rigIdMatch[1].trim();

      const filteredList = this._commonService.filteredWellBoreArr?.map(r => ({
        original: r,
        wellboreId: r?.wellboreInfo?.wellboreId?.value?.trim(),
      }));


      const rig = filteredList.find(r => r.wellboreId === rigId)?.original;

      if (!rig || !Array.isArray(rig.processSummary)) {
        return;
      }

      rig.processSummary.forEach((summary: any) => {
        if (summary?.totalAutoRejectedSurveys > 0) {
          hasAnyAutoRejected = true;
        }
        if (summary?.totalUserRejectedSurveys > 0) {
          hasAnyUserRejected = true;
        }
      });
    });



    const clusterColor = hasAnyAutoRejected
      ? 'rgba(247, 39, 39, 0.8)'
      : hasAnyUserRejected
        ? 'rgba(140, 4, 4, 0.8)'
        : 'rgba(0, 153, 51, 0.8)';

    return L.divIcon({
      html: `
          <div class="custom-cluster-wrapper">
              <div class="custom-cluster-icon" style="background-color: ${clusterColor}; color: white; border-radius: 50%; width: 40px; height: 40px; display: flex; align-items: center; justify-content: center; font-size: 16px;">
                  ${cluster.getChildCount()}
              </div>
          </div>`,
      className: '',
      iconSize: [40, 40],
    });
  }


  private createMarker(rig: any, latitude: number, longitude: number): L.Marker {
    const statusColor = this.getStatusColor(rig);

    const customIcon = L.divIcon({
      className: 'custom-leaflet-marker',
      iconSize: [20, 20],
      html: `<div style="text-align: center;">
        <div style="width: 15px; height: 15px; background-color: ${statusColor}; border-radius: 50%;"></div>
        <div style="font-size: 10px; color: black;">${rig.wellboreInfo.wellId.value}</div>
      </div>`,
    });

    const marker = L.marker([latitude, longitude], { icon: customIcon });
    marker.bindPopup(this.getMarkerPopupContent(rig));

    return marker;
  }

  private getStatusColor(rig: any): string {
    let statusColor = 'rgba(2, 255, 12, 0.6)';
    if (rig.processSummary) {
      Object.values(rig.processSummary).forEach((summary: any) => {
        if ((summary.totalUserRejectedSurveys ?? 0) > 0) {
          statusColor = 'red';
        } else if ((summary.totalAutoRejectedSurveys ?? 0) > 0) {
          statusColor = 'rgba(247, 39, 39, 0.644)';
        }
      });
    }
    return statusColor;
  }


  private getMarkerPopupContent(rig: any): string {
    const wellboreId = rig.wellboreInfo?.wellboreId?.value ?? 'N/A';
    return `
      <div style="width:100%">
        <strong class="">Wellbore Id:</strong> ${wellboreId}<br>
        <strong class="">Service Company :</strong> 
        ${rig.wellboreInfo?.serviceCompanyInfos?.map((company: any) => this._commonService.formatName(company.name)).join(', ') || 'N/A'}
      </div>
      
      <div style="margin: 10px 0; display: flex; gap: 8px; justify-content: center;">
        <button class="map-action-btn msa-btn" onclick="window.runMSA('${wellboreId}')" title="Run MSA">
          MSA
        </button>
        <button class="map-action-btn" onclick="window.viewSurveys('${wellboreId}')" title="View Surveys">
          <img src="outline/eye.png" alt="" style="width: 16px; height: 16px;">
        </button>
        <button class="map-action-btn" onclick="window.viewCharts('${wellboreId}')" title="View Charts">
          <img src="outline/area-chart.png" alt="" style="width: 16px; height: 16px;">
        </button>
        <button class="map-action-btn" onclick="window.viewReport('${wellboreId}')" title="View Report">
          <img src="outline/file-pdf.png" alt="" style="width: 16px; height: 16px;">
        </button>
      </div>

      <table class="map-view">
        <thead>
          <tr>
            <th style="min-width:120px">Name</th>
            <th style="min-width:100px">Total Surveys</th>
            <th style="min-width:100px">Auto Approved</th>
            <th style="min-width:100px">User Approved</th>
            <th style="min-width:100px">Auto Rejected</th>
            <th style="min-width:100px">User Rejected</th>
            <th>Unknown</th>
          </tr>
        </thead>
        <tbody>
          ${Object.entries(rig.processSummary || {}).map(([key, summary]: [string, any]) => `
            <tr>
              <td>${this._commonService.formatName(summary.name)}</td>
              <td>${summary.totalSurveys ?? 0}</td>
              <td><span class="auto-approved-bar"></span> ${summary.totalAutoApprovedSurveys ?? 0}</td>
              <td><span class="user-approved-bar"></span> ${summary.totalUserApprovedSurveys ?? 0}</td>
              <td><span class="auto-reject-bar"></span> ${summary.totalAutoRejectedSurveys ?? 0}</td>
              <td><span class="total-user-rejected-surveys-bar"></span> ${summary.totalUserRejectedSurveys ?? 0}</td>
              <td><span class="unknown-surveys-bar"></span> ${summary.totalUnknownSurveys ?? 0}</td>
            </tr>
          `).join('')}
        </tbody>
      </table>
    `;
  }


}


