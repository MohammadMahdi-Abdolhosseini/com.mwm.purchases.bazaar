using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Bazaar.Data;
using Bazaar.Poolakey;
using Bazaar.Poolakey.Data;
using UnityEngine;

namespace Mwm.Purchases.Bazaar
{
    public sealed class BazaarCheckoutRecoveryRequiredException : InvalidOperationException
    {
        internal BazaarCheckoutRecoveryRequiredException(bool settled) : base(settled
            ? "Restore purchases before starting another Bazaar checkout."
            : "Bazaar checkout is still unresolved. Return from checkout or restart the game, then restore purchases.") { }
    }

    public sealed class BazaarPaymentProvider : IPaymentProvider
    {
        private readonly string publicKey;
        private Payment payment;

        public BazaarPaymentProvider(string publicKey)
        {
            if (string.IsNullOrWhiteSpace(publicKey))
                throw new ArgumentException("A Bazaar billing public key is required.", nameof(publicKey));
            this.publicKey = publicKey.Trim();
        }

        private static readonly TimeSpan CheckoutTimeout = TimeSpan.FromMinutes(3);
        private Task<Result<PurchaseInfo>> checkout;
        private bool checkoutInterrupted;

        public string StoreId => "bazaar";
        public bool SupportsDynamicPricing => true;

        public async Task<bool> ConnectAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (Application.platform != RuntimePlatform.Android)
                return false;
            payment ??= new Payment(new PaymentConfiguration(SecurityCheck.Enable(publicKey)));
            if (payment.IsConnected)
                return true;
            var result = await payment.Connect();
            cancellationToken.ThrowIfCancellationRequested();
            return result.status == Status.Success && result.data;
        }

        public void Disconnect() => payment?.Disconnect();

        public async Task<IReadOnlyList<StorePrice>> GetPricesAsync(IReadOnlyList<string> skus, ProductKind kind,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var result = await Connected().GetSkuDetails(string.Join(",", skus), ToSkuType(kind));
            cancellationToken.ThrowIfCancellationRequested();
            return Read(result).Select(item => new StorePrice(item.sku, item.price)).ToArray();
        }

        public async Task<IReadOnlyList<StoreTransaction>> GetPurchasesAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var completedCheckout = checkoutInterrupted && checkout?.IsCompleted == true ? checkout : null;
            var result = await Connected().GetPurchases();
            cancellationToken.ThrowIfCancellationRequested();
            var transactions = Read(result).Select(Map).ToArray();
            if (completedCheckout != null && ReferenceEquals(checkout, completedCheckout))
            {
                _ = completedCheckout.Exception;
                checkout = null;
                checkoutInterrupted = false;
            }
            return transactions;
        }

        public async Task<StoreTransaction> PurchaseAsync(string sku, ProductKind kind, string payload, string offerToken,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (checkoutInterrupted)
                throw new BazaarCheckoutRecoveryRequiredException(checkout?.IsCompleted == true);
            if (checkout != null && !checkout.IsCompleted)
                return new StoreTransaction(sku, null, null, StorePurchaseStatus.Pending);

            checkout = Connected().Purchase(sku, ToSkuType(kind), payload: payload ?? "", dynamicPriceToken: offerToken);
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            if (await Task.WhenAny(checkout, Task.Delay(CheckoutTimeout, timeout.Token)) != checkout)
            {
                checkoutInterrupted = true;
                cancellationToken.ThrowIfCancellationRequested();
                return new StoreTransaction(sku, null, null, StorePurchaseStatus.Pending);
            }

            timeout.Cancel();
            var result = await checkout;
            if (result.status == Status.Success && result.data != null)
                return Map(result.data);
            return new StoreTransaction(sku, null, null,
                result.status == Status.Canceled ? StorePurchaseStatus.Canceled : StorePurchaseStatus.Failed);
        }

        public async Task<bool> ConsumeAsync(string token, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var result = await Connected().Consume(token);
            cancellationToken.ThrowIfCancellationRequested();
            return result.status == Status.Success && result.data;
        }

        private Payment Connected() => payment?.IsConnected == true ? payment :
            throw new InvalidOperationException("Connect to Bazaar before using billing.");

        private static T Read<T>(Result<T> result) => result.status == Status.Success ? result.data :
            throw new InvalidOperationException($"Bazaar billing returned {result.status}: {result.message}");

        private static SKUDetails.Type ToSkuType(ProductKind kind) =>
            kind == ProductKind.Subscription ? SKUDetails.Type.subscription : SKUDetails.Type.inApp;

        private static StoreTransaction Map(PurchaseInfo item) => new(item.productId, item.purchaseToken, item.orderId,
            item.purchaseState == PurchaseInfo.State.Purchased && item.packageName == Application.identifier
                ? StorePurchaseStatus.Purchased : StorePurchaseStatus.Failed,
            item.originalJson, item.dataSignature);
    }
}
