---
name: mwm-purchases-bazaar
description: Use when using the com.mwm.purchases.bazaar adapter for Unity Bazaar billing, Poolakey purchases, or dynamic pricing.
---

# MWM purchases bazaar

## Implementations

Install the Purchases dependency, construct `BazaarPaymentProvider` with the game's billing public key, connect on the main thread and inject it into `PurchaseService`. Disconnect at teardown. Use a Bazaar build and pass the existing dynamic-price token when the flow requires one.

## Best practices

Reconcile existing Poolakey copies and Gradle declarations before enabling the package. A missing checkout or trial eligibility callback can leave the reviewed bridge awaiting completion. Treat an interrupted checkout as an unknown result until reconciliation.

## Verify the integration

On a Bazaar device, test connect, prices, canceled checkout, restore, consume and dynamic pricing when used.

## Use cases

Show Bazaar product pricing in a paywall. Reconcile inventory after an interrupted checkout.

For complete setup and dependency details, read README.md and package.json from the installed package or its matching Git tag. Check the project manifest and lockfile for the revision actually in use.
