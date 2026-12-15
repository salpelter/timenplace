export function reportMapClick(map, L, dotNetRef) {
    let marker = null;

    const handleClick = (e) => {
        const { lat, lng } = e.latlng.wrap();

        if (marker) {
            marker.setLatLng([lat, lng]);
        } else {
            marker = L.marker([lat, lng]).addTo(map);
        }

        dotNetRef.invokeMethodAsync('HandleMapClick', lat, lng);
    };

    map.on('click', handleClick);

    // DotNet is Blazor's global interop API, not the reference above
    return DotNet.createJSObjectReference({
        dispose() {
            map.off('click', handleClick);

            if (marker) {
                map.removeLayer(marker);
                marker = null;
            }
        }
    });
}
