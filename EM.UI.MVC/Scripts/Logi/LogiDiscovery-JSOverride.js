function removeItems() {
    const routeContainer = document.querySelector(
        '[data-testid="platform-sidebar-routes"]',
    );

    if (routeContainer) {
        // Remove the Logi Symphony 'Home'
        Array.from(routeContainer.children).forEach((child) => {
            if (child.textContent.trim() === "Home") {
                routeContainer.removeChild(child);
            }
        });

        const bottomMenuItems = document.querySelector(
            '[data-testid="platform-sidebar-menus"]',
        );
        // Remove the bottom section
        if (bottomMenuItems) {
            bottomMenuItems.remove();
        }
    }
}



if (window.self !== window.top) {
    // Create a MutationObserver to watch for changes in the document body
    const observer = new MutationObserver(function (mutationsList, observer) {
        const routeContainer = document.querySelector(
            '[data-testid="platform-sidebar-routes"]',
        );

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
