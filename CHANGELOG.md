# Changelog

## [0.1.5] - 2026-12-06

- Allow checkout recovery after the original checkout settles and inventory is restored. Supply Bazaar Android artifact verification markers.

## [0.1.4] - 2026-12-05

- Update the README and package adoption skill.

## [0.1.3]

- Use the pinned Poolakey Unity bridge from the MWM fork.

## [0.1.2]

- Add the MIT license for MWM-owned code and documentation.

- Align Kotlin standard library dependencies through a single BOM on Android.

## [0.1.1] - 2026-11-29

- Bound checkout and subscription trial checks. Require inventory reconciliation after an ambiguous checkout.
- Add the package adoption skill and update the integration guidance.

## Unreleased

- Bound checkout and trial eligibility waits. An interrupted checkout stays pending and blocks a new checkout on that provider. Restore purchases after restarting.

## 0.1.0

- Add Bazaar purchase, pricing, restore, and consume through the Poolakey bridge.
- Configure the Aliyun mirror for Google Maven dependencies in generated Android builds.
