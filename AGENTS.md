# com.mwm.purchases.bazaar

## Use in a game

Install Purchases 0.1.0. Construct `BazaarPaymentProvider` with the game's Bazaar billing RSA public key, await `ConnectAsync` on the main thread, inject it into `PurchaseService`, and disconnect at teardown. Use a Bazaar build preset and preserve dynamic-price offer tokens where required. See [README.md](README.md) and [package.json](package.json) for installation and dependencies.

## Functional gaps and adoption work

Install the separately distributed Poolakey Unity bridge. Reconcile existing SDK copies and Gradle dependency declarations during adoption. Interrupted checkout remains blocked until its native callback settles and inventory is restored. Restart the game and restore if the callback never arrives.

## Verify changes

On a Bazaar Android build, verify connect, prices, a dynamic-price purchase, canceled checkout, restore and consumption with the real SKU catalog.
