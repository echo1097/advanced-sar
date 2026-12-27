# Advanced SAR - Search & Rescue Quality of Life

![Advanced SAR logo](assets/splash-logo-small.png)

## Features

- Toggle color-coded markers on the tactical map for life boats/rafts, see how many survivors are aboard each one.
- From a ship or helicopter's **Orders > Search & Rescue** menu, choose **Begin SAR** to rescue friendly survivors first, then neutral survivors. **Begin SAR for Enemy Survivors** targets only enemy rafts. **Cancel SAR** stops either order.
- Helicopters can head for neutral rafts once all reachable friendly rafts have enough seats on the way. Within each side, helicopters spread out across rafts and prioritize by survivor count, then distance. They check fuel for the round trip.
- When a raft has more survivors than one helicopter can seat, more helicopters join until there are enough free seats for everyone. The first to arrive picks up while the others hold nearby, then they take turns. Waiting helicopters move on if they are no longer needed or if nobody gets picked up for five in-game minutes.
- Starting either order from a ship dispatches idle airborne helicopters with free seats and prepares available helicopters on board. Existing patrols, formations, transport missions, waypoints and launches stay intact. Use **Begin SAR** on an individual helicopter to redirect it yourself.
- The flight deck selects the rescue, transport, passenger, ferry, or empty loadout with the most seats. You can cancel a queued launch from the flight deck.
- Helicopters descend, hover for pickup, and move on to another raft if they have room and fuel.
- Helicopters return to where they launched from (ship, airfield, etc), unload survivors, and relaunch automatically if reachable rafts remain. 
- When another raft is reachable and the deck is clear for departure, a healthy helicopter unloads at touchdown, keeps its rotors spinning, hot-refuels on deck if below 70% fuel (or if needed for the next raft), and takes off from the same spot. Helicopters that need servicing use the normal recovery sequence.
- If you cancel during the vertical lift from the deck, the helicopter finishes climbing before handing back control. If the home deck becomes unavailable during a rescue flight, SAR ends and the helicopter reports it in the status terminal.

## Saving and loading

New saves keep your normal raft pickup setting and player waypoints. The temporary SAR waypoint is omitted. If the helicopter is still using SAR pickup height, the save uses its earlier altitude. After reloading, use **Begin SAR** to restart the rescue.

## Roadmap

- Ship SAR launches only as many helicopters as the survivors need, and checks distance and fuel before launching.
- Tweaks and improvements for preformance and stability
- Improving pathing and logic
- More realistic searching 

## Credits

Sea Power mod loader by Kanalratte and AGM-114. [R.A.T.S. Keel on Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3835527459)

Uicons by [Flaticon](https://www.flaticon.com/uicons).

Logo background courtesy of [U.S. Army](https://www.army.mil/article/162132/sarex_in_the_arabian_gulf).

U.S. Navy SH-60B Seahawk photo via [NARA on GetArchive](https://nara.getarchive.net/media/aerial-stern-view-of-a-us-navy-usn-sh-60b-seahawk-helicopter-antisubmarine-38f96b).
