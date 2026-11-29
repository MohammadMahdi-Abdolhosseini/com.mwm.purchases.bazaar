# MWM Bazaar Billing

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

The bridge is the pinned integration from the Porrang workspace snapshot. Poolakey Android is resolved from its upstream Maven coordinate. Review the applicable SDK distribution terms when distributing the package.

The Android Gradle setup adds the Aliyun Google Maven mirror alongside Google's repository. It preserves existing project repository settings.
