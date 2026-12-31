# Repository cleanup review

## Scope

The working repository is the SINDROM WinForms solution targeting .NET Framework 4.7.2. The existing [file inventory](FILE_INVENTORY.csv) records project inclusion, designer relationships, available business-code references and upstream comparison. It is a static inventory, and some files have metadata-only coverage.

At the start of this pass the working tree already contained changes to `PMS/AdminPasswordSetup.cs` and `PMS/PMS.csproj`. These changes were preserved. The local branch is `local/pms-cleanup-20261204`.

## Reference cleanup

- Removed a repeated upstream URL from the README while retaining the author's attribution and the link in THIRD_PARTY_NOTICES.md.
- Removed a redundant remote license URL from the origin document. The local LICENSE retains the MIT notice.
- Removed the generic Visual Studio ignore-template update URL from .gitignore.
- Kept the upstream attribution, license, third-party notices, and product image source records. They document the origin and rights of retained material.
- The legacy SURGEON MEDICAL brand was not found in the inspected project text files. This does not establish that all embedded images contain no legacy branding.

## Asset and file decisions

The tracked baseline contains 279 files, including 102 C# files, 39 RESX files and 99 image files. One exact duplicate image group was found by SHA-256:

- `PMS/Assets/Products/lazz-096.jpg` and `PMS/Assets/Products/lazz-097.jpg`.

The two image keys occur in separate catalog seed records and source entries. Both were retained because an existing database may refer to either key. A future change can share an image after checking existing records and preserving compatibility.

No source, designer, resource, migration or database record was deleted. Legacy forms and resources can be reached through navigation or designer bindings, and static references alone do not prove they are unused. The earlier [project audit](PROJECT_AUDIT.md) records repeated grid styling and the remaining legacy form work. No database commands were run in this pass.

## Verification

Debug and Release builds completed successfully using Visual Studio MSBuild. The stock and offer pricing test script passed 11 tests. These checks do not cover interactive navigation, live SQL integration or all business workflows. No authentication or security assessment was performed in this pass.

## Release status

No commit or push was made. The remote remains the existing SINDROM repository. A read-only remote check returned master at 6e0130dd941fe56775e9998db701b93a42d0d32a, while the local cleanup branch is based on 559c661. The remote differs. Reconcile and review the remote changes before any upload. Review the final diff and approve the target branch before any upload. Product image reuse permission remains unconfirmed and should be resolved before distribution.
