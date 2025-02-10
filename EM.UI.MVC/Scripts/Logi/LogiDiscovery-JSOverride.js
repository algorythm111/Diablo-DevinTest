//This script should not be converted into Angular as this will not be used by EM and only this code will used in Logi App Styling JS Override file only.
function removeItems() {
    const routeContainer = document.querySelector('[data-testid="platform-sidebar-routes"]');
    if (routeContainer) {
        let elements = [];
        // Collecting the Left Hand Side Menu Items
        for (const element of routeContainer.children) {
            const child = element;

            if (child.textContent.trim() === "Home" || child.textContent.trim() === "Data Sources") {
                elements.push(child);
            }
        }
        //Removing both Home & Data Source from the left side menu in one go.
        elements.forEach(element => element.remove());

        const bottomMenuItems = document.querySelector('[data-testid="platform-sidebar-menus"]');
        // Remove the bottom section
        if (bottomMenuItems) {
            bottomMenuItems.remove();
        }
    }
}

if (window.self !== window.top) {
    // Create a MutationObserver to watch for changes in the document body
    const observer = new MutationObserver(function (mutationsList, observer) {
        const routeContainer = document.querySelector('[data-testid="platform-sidebar-routes"]');

        if (routeContainer) {
            removeItems();
            observer.disconnect(); // Stop observing after we have removed the items
        }
    });

    // Start observing the body for changes
    observer.observe(document.body, {
        childList: true, // Observe direct children of the body
        subtree: true,   // Observe all descendants of the body
    });
}
