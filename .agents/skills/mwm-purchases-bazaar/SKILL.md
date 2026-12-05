---
name: mwm-purchases-bazaar
description: Use when using the Bazaar adapter for Poolakey checkout, inventory restore, or dynamic-price offers in Unity.
---

# MWM Bazaar Billing

## How to use

Install MWM Purchases and the pinned Poolakey Unity bridge from the package README. Its Git URL contains `PoolakeyUnitySdk.git` plus the package path and revision. Use the Bazaar build preset or the default Android storefront where applicable.

## Implementation

Construct `BazaarPaymentProvider` with the app's Bazaar billing RSA public key, connect it on the Unity main thread, and inject it into `PurchaseService`. Keep the game product IDs stable while mapping them to Bazaar SKUs. Pass an offer token to `PurchaseAsync` only for a configured dynamic-price offer. Disconnect when the billing owner closes.

## Best practices

Reconcile legacy Poolakey plugins and Gradle declarations before adopting the adapter. Keep pricing policy and entitlement decisions in the game. A timed-out checkout can return `Pending` and prevent another checkout on that provider. Tell the player to restart and run `RestoreAsync` to reconcile inventory before trying again.

## Verify

Use a Bazaar Android test build to exercise connection, SKU pricing, canceled checkout, verified restore, consumption, and a configured dynamic-price offer if used.

For exact dependencies and supported versions, check the installed package's README and package.json and match them to the project's manifest and lockfile.
