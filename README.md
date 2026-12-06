# MWM Bazaar Billing

Install the MWM Poolakey Unity Bridge first using **Install package from git URL** in Unity Package Manager.

`https://github.com/MohammadMahdi-Abdolhosseini/PoolakeyUnitySdk.git?path=/Packages/com.mwm.poolakey.unity#mwm-upm-v0.1.0`

Install alongside MWM Purchases. Instantiate `new BazaarPaymentProvider(billingPublicKey)` from `Mwm.Purchases.Bazaar`, connect on Unity's main thread, then pass the provider to `PurchaseService`. Use the billing RSA public key from the Bazaar developer portal. Product definitions and fulfillment stay in your game.

```csharp
IPaymentProvider provider = new BazaarPaymentProvider(billingPublicKey);
if (await provider.ConnectAsync(cancellationToken))
{
    var purchases = new PurchaseService(provider, gameFulfillment, products);
    RestoreResult restored = await purchases.RestoreAsync(cancellationToken);
    // Apply restored.OwnedProducts to the game's permanent entitlements.
}
```

The package integrates the Poolakey Unity bridge and resolves Poolakey Android 2.0.0 from JitPack during the Bazaar build. Ordinary Android builds select Bazaar by default. The MWM build presets select the store automatically.

## SDK source

The Poolakey Unity bridge is installed from the MWM fork. Poolakey Android is resolved from its upstream Maven coordinate. Review the applicable SDK distribution terms when distributing the package.

The Android Gradle setup adds the Aliyun Google Maven mirror alongside Google's repository. It preserves existing project repository settings.

## Adoption guide

Use dynamic-price tokens only for configured offers. If checkout times out, restore inventory after the original checkout settles before retrying. `BazaarCheckoutRecoveryRequiredException` tells the UI when recovery is needed. If the store never delivers the callback, restart the game and restore inventory.

See the [package skill](.agents/skills/mwm-purchases-bazaar/SKILL.md) for implementation, migration, and verification guidance.
