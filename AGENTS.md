# com.mwm.purchases.bazaar

## Use in a game

Install Purchases 0.1.0. Construct `BazaarPaymentProvider` with the game's Bazaar billing RSA public key, await `ConnectAsync` on the main thread, inject it into `PurchaseService`, and disconnect at teardown. Use a Bazaar build preset and preserve dynamic-price offer tokens where required. See [README.md](README.md) and [package.json](package.json) for installation and dependencies.

## Current game implementations

Deck-Fleet embeds the Bazaar bridge under `Assets/Plugins/Bazaar` and calls it through `PaymentManager`. Cobal has its own `BazaarPaymentProvider`, `BazaarPaymentInitializer`, and store Gradle handling.

Source review of the Deck-Fleet checkout (Unity 6000.4.11f1) and the Cobal checkout (Unity 6000.0.25f1). Neither game lists this package in its UPM manifest or lockfile. Runtime behavior in those projects was not exercised.

## Functional gaps and adoption work

The package bundles its own Poolakey Unity bridge. Reconcile existing SDK copies and Gradle dependency declarations during adoption. Adapter cancellation is checked around SDK awaits; the Poolakey bridge bounds connect, inventory and consume waits, but purchase and the trial eligibility callback can remain pending indefinitely.

## Verify changes

On a Bazaar Android build, verify connect, prices, a dynamic-price purchase, canceled checkout, restore and consumption with the real SKU catalog.
