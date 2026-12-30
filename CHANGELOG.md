## v1.4.9-pre.2 (prerelease)

Changes since v1.4.9-pre.1:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.4.9-pre.1 (prerelease)

Changes since v1.4.8:

- Bump Polyfill from 12.1.0 to 12.2.0 (dependabot[bot])
- Bump the ktsu group with 1 update (dependabot[bot])
- Pin ktsu SDKs to one version (github-actions[bot])

## v1.4.8 (patch)

Changes since v1.4.7:

- [patch] Refuse a persona or service name with a NUL or a lone surrogate on every store (Claude)

## v1.4.7 (patch)

Changes since v1.4.6:

- Drain in-flight store calls before Dispose clears the cache [patch] (Claude)

## v1.4.7-pre.1 (prerelease)

Changes since v1.4.6:

- Bump the ktsu group with 10 updates (dependabot[bot])

## v1.4.6 (patch)

Changes since v1.4.5:

- [patch] Keep a Windows store out of a service whose name extends its own past a colon (matt-edmondson)
- [patch] Write List\<char\> and other char collection secrets as one string so emoji survive (Claude)

## v1.4.6-pre.2 (prerelease)

Changes since v1.4.6-pre.1:

- Bump Polyfill from 12.0.0 to 12.1.0 (dependabot[bot])

## v1.4.6-pre.1 (prerelease)

Changes since v1.4.5:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.4.5 (patch)

Changes since v1.4.4:

- [patch] Write char[], Memory\<char\> and char secrets as one string so emoji survive (Claude)

## v1.4.4 (patch)

Changes since v1.4.3:

- Merge main into fix/214-raw-supplementary-characters (matt-edmondson)
- Unescape supplementary characters without unsafe code [patch] (Claude)
- Merge remote-tracking branch 'origin/main' into fix/214-raw-supplementary-characters (Claude)
- Write emoji and other supplementary characters as raw UTF-8 in credential JSON [patch] (Claude)

## v1.4.3 (patch)

Changes since v1.4.2:

- ci: call the shared Update SDKs workflow instead of the inline script (#225) (matt-edmondson)

## v1.4.2 (patch)

Changes since v1.4.1:

- Pin System.Text.Json to 10.0.16 and enable transitive pinning (#224) (matt-edmondson)

## v1.4.2-pre.2 (prerelease)

Changes since v1.4.2-pre.1:

- Bump Polyfill from 11.4.5 to 12.0.0 (dependabot[bot])

## v1.4.2-pre.1 (prerelease)

Changes since v1.4.1:

- Bump the ktsu group with 11 updates (dependabot[bot])

## v1.4.1 (patch)

Changes since v1.4.0:

- Refuse a null non-nullable property in the in-memory store too [patch] (#212) (matt-edmondson)

## v1.4.0 (minor)

Changes since v1.3.0:

- Zero the native plaintext TryGet loads before freeing it (#209) (matt-edmondson)
- Read a stored value its SemanticString type refuses as not found [patch] (#217) (matt-edmondson)
- Refuse a lone surrogate when saving instead of storing U+FFFD [patch] (#218) (matt-edmondson)
- Suppress Polyfill shim drift in package validation [patch] (#220) (matt-edmondson)
- Refuse a null non-nullable credential property when reading or saving (#204) (matt-edmondson)
- Ignore Dispose on the process-wide Instance [patch] (#202) (matt-edmondson)
- Write credential JSON with relaxed escaping so Windows' blob cap counts real bytes (#203) (matt-edmondson)
- Refuse an unregistered Credential subclass in every store's Save, not only AddOrReplace [patch] (#207) (matt-edmondson)
- Drop the type parameter name from the ArgumentExceptions RegisterDerivedType throws (Claude)
- [minor] Let consumers register their own Credential subclasses (Claude)
- Move schema caching into a testable NativeHandleCache (Claude)
- Throw CredentialStoreException, not TypeInitializationException, when libsecret is missing [patch] (Claude)
- Merge main into fix/166-macos-itemref-without-secret (matt-edmondson)
- Look macOS items up by reference without decrypting the secret [patch] (matt-edmondson)
- Zero an over-limit credential blob in the Windows store [patch] (matt-edmondson)
- Move CI onto the shared ci-shared.yml pipeline (Claude)
- Cover ThrowIfError with a GError built by glib (Claude)
- Read GError.message at its real offset on 64-bit Linux [patch] (Claude)
- [patch] Return null, not throw, for stored JSON with no $type discriminator (Claude)
- Merge main into the Linux scrubbing branch (Claude)
- test: cover the Linux store's scrub path in the shared layer [patch] (Claude)
- fix: scrub Linux Secret Service plaintext like Windows and macOS [patch] (Claude)
- fix: serialize cache and store mutations per persona [patch] (Claude)
- test: address SonarCloud findings on the scrubbing tests (matt-edmondson)
- fix: scrub plaintext credential buffers before releasing them [patch] (matt-edmondson)
- Gate Dependabot auto-merge on CI actually being green (Claude)
- fix: persist a credential before caching it in AddOrReplace [patch] (matt-edmondson)
- ci: adopt the consolidated .NET workflow [patch] (Claude)
- ci: make the SonarQube quality gate opt in [patch] (matt-edmondson)
- ci: adopt the unified dotnet workflow [patch] (matt-edmondson)
- chore: store icon.png in LFS as .gitattributes declares (matt-edmondson)
- docs: scope build badge to the default branch (matt-edmondson)
- docs: correct README, DESCRIPTION and TAGS metadata (matt-edmondson)
- Stop Update SDKs failing when there is nothing to update (matt-edmondson)
- Fix ktsu.Sdk 2.27 analyzer errors: Polyfill PrivateAssets, InternalsVisibleTo [patch] (matt-edmondson)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- Sync .editorconfig (KtsuTools)
- Sync global.json (KtsuTools)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- chore: update ktsu.Sdk to 2.21.1 [patch] (matt-edmondson)
- chore: resolve package version merge conflict (matt-edmondson)
- chore: remove unused SourceLink package versions (matt-edmondson)
- chore: reconcile package references and central versions (matt-edmondson)
- Refresh README for 2.0.0 surface (Claude)

## v1.3.63-pre.3 (prerelease)

Changes since v1.3.63-pre.2:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.63-pre.2 (prerelease)

Changes since v1.3.63-pre.1:

- Bump MSTest.Sdk from 4.4.1 to 4.5.1 (dependabot[bot])
- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.63-pre.1 (prerelease)

Changes since v1.3.62:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.62 (patch)

Changes since v1.3.61:

- Merge main into fix/166-macos-itemref-without-secret (matt-edmondson)
- Look macOS items up by reference without decrypting the secret [patch] (matt-edmondson)

## v1.3.61 (patch)

Changes since v1.3.60:

- Move schema caching into a testable NativeHandleCache (Claude)
- Throw CredentialStoreException, not TypeInitializationException, when libsecret is missing [patch] (Claude)

## v1.3.60 (patch)

Changes since v1.3.59:

- Zero an over-limit credential blob in the Windows store [patch] (matt-edmondson)

## v1.3.60-pre.3 (prerelease)

Changes since v1.3.60-pre.2:

- Bump Polyfill from 11.4.1 to 11.4.3 (dependabot[bot])

## v1.3.60-pre.2 (prerelease)

Changes since v1.3.60-pre.1:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.60-pre.1 (prerelease)

Changes since v1.3.59:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.59 (patch)

Changes since v1.3.58:

- Move CI onto the shared ci-shared.yml pipeline (Claude)

## v1.3.58 (patch)

Changes since v1.3.57:

- Cover ThrowIfError with a GError built by glib (Claude)
- Read GError.message at its real offset on 64-bit Linux [patch] (Claude)

## v1.3.58-pre.1 (prerelease)

Changes since v1.3.57:

- Bump Polyfill from 11.4.0 to 11.4.1 (dependabot[bot])
- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.57 (patch)

Changes since v1.3.56:

- [patch] Return null, not throw, for stored JSON with no $type discriminator (Claude)

## v1.3.56 (patch)

Changes since v1.3.55:

- Merge main into the Linux scrubbing branch (Claude)
- test: cover the Linux store's scrub path in the shared layer [patch] (Claude)
- fix: scrub Linux Secret Service plaintext like Windows and macOS [patch] (Claude)

## v1.3.55 (patch)

Changes since v1.3.54:

- fix: serialize cache and store mutations per persona [patch] (Claude)

## v1.3.54 (patch)

Changes since v1.3.53:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.53 (patch)

Changes since v1.3.52:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.52 (patch)

Changes since v1.3.51:

- Bump the ktsu group with 10 updates (dependabot[bot])

## v1.3.51 (patch)

Changes since v1.3.50:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.50 (patch)

Changes since v1.3.49:

- Bump Polyfill from 11.3.0 to 11.4.0 (dependabot[bot])
- Bump the ktsu group with 10 updates (dependabot[bot])

## v1.3.49 (patch)

Changes since v1.3.48:

- Bump the ktsu group with 11 updates (dependabot[bot])

## v1.3.48 (patch)

Changes since v1.3.47:

- Bump MSTest.Sdk from 4.4.0 to 4.4.1 (dependabot[bot])
- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.47 (patch)

Changes since v1.3.46:

- test: address SonarCloud findings on the scrubbing tests (matt-edmondson)
- fix: scrub plaintext credential buffers before releasing them [patch] (matt-edmondson)

## v1.3.46 (patch)

Changes since v1.3.45:

- Bump the ktsu group with 11 updates (dependabot[bot])

## v1.3.45 (patch)

Changes since v1.3.44:

- Gate Dependabot auto-merge on CI actually being green (Claude)

## v1.3.44 (patch)

Changes since v1.3.43:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.43 (patch)

Changes since v1.3.42:

- fix: persist a credential before caching it in AddOrReplace [patch] (matt-edmondson)

## v1.3.42 (patch)

Changes since v1.3.41:

- ci: adopt the consolidated .NET workflow [patch] (Claude)

## v1.3.41 (patch)

Changes since v1.3.40:

- Bump Polyfill from 11.2.0 to 11.3.0 (dependabot[bot])
- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.40 (patch)

Changes since v1.3.39:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.39 (patch)

Changes since v1.3.38:

- Bump the system group with 1 update (dependabot[bot])
- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.38 (patch)

Changes since v1.3.37:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.37 (patch)

Changes since v1.3.36:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.36 (patch)

Changes since v1.3.35:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.35 (patch)

Changes since v1.3.34:

- Bump MSTest.Sdk from 4.3.3 to 4.4.0 (dependabot[bot])
- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.34 (patch)

Changes since v1.3.33:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.33 (patch)

Changes since v1.3.32:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.32 (patch)

No significant changes detected since v1.3.31.

## v1.3.31 (patch)

Changes since v1.3.30:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.30 (patch)

Changes since v1.3.29:

- ci: make the SonarQube quality gate opt in [patch] (matt-edmondson)
- ci: adopt the unified dotnet workflow [patch] (matt-edmondson)

## v1.3.29 (patch)

Changes since v1.3.28:

- Bump the ktsu group with 11 updates (dependabot[bot])

## v1.3.28 (patch)

No significant changes detected since v1.3.27.

## v1.3.27 (patch)

Changes since v1.3.26:

- Bump the ktsu group with 10 updates (dependabot[bot])

## v1.3.26 (patch)

Changes since v1.3.25:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.25 (patch)

Changes since v1.3.24:

- Bump the ktsu group with 11 updates (dependabot[bot])

## v1.3.24 (patch)

Changes since v1.3.23:

- chore: store icon.png in LFS as .gitattributes declares (matt-edmondson)
- docs: scope build badge to the default branch (matt-edmondson)
- docs: correct README, DESCRIPTION and TAGS metadata (matt-edmondson)

## v1.3.23 (patch)

Changes since v1.3.22:

- Stop Update SDKs failing when there is nothing to update (matt-edmondson)

## v1.3.22 (patch)

Changes since v1.3.21:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.21 (patch)

Changes since v1.3.20:

- Fix ktsu.Sdk 2.27 analyzer errors: Polyfill PrivateAssets, InternalsVisibleTo [patch] (matt-edmondson)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- Sync .editorconfig (KtsuTools)
- Sync global.json (KtsuTools)
- Sync .github\workflows\dotnet.yml (KtsuTools)

## v1.3.20 (patch)

Changes since v1.3.19:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.19 (patch)

Changes since v1.3.18:

- chore: update ktsu.Sdk to 2.21.1 [patch] (matt-edmondson)

## v1.3.18 (patch)

Changes since v1.3.17:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.17 (patch)

Changes since v1.3.16:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.16 (patch)

Changes since v1.3.15:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.15 (patch)

Changes since v1.3.14:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.14 (patch)

Changes since v1.3.13:

- Bump the ktsu group with 10 updates (dependabot[bot])

## v1.3.13 (patch)

Changes since v1.3.12:

- Bump Polyfill from 10.11.0 to 10.11.2 (dependabot[bot])
- Bump the ktsu group with 9 updates (dependabot[bot])

## v1.3.12 (patch)

Changes since v1.3.11:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.3.11 (patch)

Changes since v1.3.10:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.3.10 (patch)

Changes since v1.3.9:

- chore: resolve package version merge conflict (matt-edmondson)
- chore: remove unused SourceLink package versions (matt-edmondson)
- chore: reconcile package references and central versions (matt-edmondson)

## v1.3.9 (patch)

Changes since v1.3.8:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.3.8 (patch)

Changes since v1.3.7:

- Sync .github\workflows\update-sdks.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\dependabot.yml (ktsu[bot])
- Sync .gitignore (ktsu[bot])
- Sync .gitattributes (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.3.7 (patch)

Changes since v1.3.6:

- Bump Polyfill from 10.8.0 to 10.8.1 (dependabot[bot])
- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.3.6 (patch)

Changes since v1.3.5:

- Bump Polyfill from 10.7.2 to 10.8.0 (dependabot[bot])

## v1.3.5 (patch)

Changes since v1.3.4:

- Bump Polyfill from 10.7.0 to 10.7.2 (dependabot[bot])

## v1.3.4 (patch)

Changes since v1.3.3:

- Bump Polyfill from 10.6.0 to 10.7.0 (dependabot[bot])

## v1.3.3 (patch)

Changes since v1.3.2:

- Bump Polyfill from 10.5.1 to 10.6.0 (dependabot[bot])

## v1.3.2 (patch)

Changes since v1.3.1:

- Bump MSTest.Sdk from 4.2.2 to 4.2.3 (dependabot[bot])

## v1.3.1 (patch)

Changes since v1.3.0:

- Refresh README for 2.0.0 surface (Claude)

## v1.3.0 (minor)

Changes since v1.2.0:

- Add native-store integration tests + split EnumerateKeys (Claude)
- Pass test project via --project flag (Claude)
- Drop `--logger` from dotnet test in cross-platform workflow (Claude)
- Force CRLF working-tree line endings for .cs files (Claude)
- Rewrite persistence layer to use platform-native credential stores (Claude)
- Add TAGS.md with NuGet package tags (matt-edmondson)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- Remove legacy build scripts (matt-edmondson)
- Refactor project structure and update dependencies; enhance test assertions for clarity (matt-edmondson)
- Remove .github\workflows\project.yml (matt-edmondson)
- Refactor CredentialCache to use a dedicated data model and enhance persistence management (matt-edmondson)
- Update project configuration files, add new workflows, and enhance SDK management (matt-edmondson)
- Update .editorconfig, .gitignore, .gitattributes, .mailmap, .runsettings, and PSBuild.psm1 for improved configurations and cleanup (matt-edmondson)
- Update package references in CredentialCache.csproj (matt-edmondson)
- Remove Directory.Build.props and Directory.Build.targets files; add copyright notices to CredentialCache files. (matt-edmondson)
- Enhance README with detailed project description, features, installation instructions, and usage examples. Update project SDK references in .csproj files for CredentialCache and its tests. (matt-edmondson)
- Remove Copilot instructions document (matt-edmondson)
- Update packages (matt-edmondson)
- Add LICENSE template (matt-edmondson)

## v1.2.4-pre.16 (prerelease)

Changes since v1.2.4-pre.15:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync .editorconfig (ktsu[bot])
- Sync .gitattributes (ktsu[bot])
- Sync .gitignore (ktsu[bot])
- Sync .mailmap (ktsu[bot])
- Sync .runsettings (ktsu[bot])

## v1.2.4-pre.15 (prerelease)

Changes since v1.2.4-pre.14:

- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync .editorconfig (ktsu[bot])
- Sync .gitattributes (ktsu[bot])
- Sync .gitignore (ktsu[bot])
- Sync .mailmap (ktsu[bot])
- Sync .runsettings (ktsu[bot])

## v1.2.4-pre.14 (prerelease)

No significant changes detected since v1.2.4-pre.13.

## v1.2.4-pre.13 (prerelease)

No significant changes detected since v1.2.4-pre.12.

## v1.2.4-pre.12 (prerelease)

No significant changes detected since v1.2.4-pre.11.

## v1.2.4-pre.11 (prerelease)

No significant changes detected since v1.2.4-pre.10.

## v1.2.4-pre.10 (prerelease)

No significant changes detected since v1.2.4-pre.9.

## v1.2.4-pre.9 (prerelease)

No significant changes detected since v1.2.4-pre.8.

## v1.2.4-pre.8 (prerelease)

No significant changes detected since v1.2.4-pre.7.

## v1.2.4-pre.7 (prerelease)

No significant changes detected since v1.2.4-pre.6.

## v1.2.4-pre.6 (prerelease)

No significant changes detected since v1.2.4-pre.5.

## v1.2.4-pre.5 (prerelease)

No significant changes detected since v1.2.4-pre.4.

## v1.2.4-pre.4 (prerelease)

No significant changes detected since v1.2.4-pre.3.

## v1.2.4-pre.3 (prerelease)

No significant changes detected since v1.2.4-pre.2.

## v1.2.4-pre.2 (prerelease)

No significant changes detected since v1.2.4-pre.1.

## v1.2.4-pre.1 (prerelease)

Changes since v1.2.3:

- Sync scripts\PSBuild.psm1 (ktsu[bot])

## v1.2.3 (patch)

Changes since v1.2.2:

- Remove Directory.Build.props and Directory.Build.targets files; add copyright notices to CredentialCache files. (matt-edmondson)
- Enhance README with detailed project description, features, installation instructions, and usage examples. Update project SDK references in .csproj files for CredentialCache and its tests. (matt-edmondson)

## v1.2.3-pre.1 (prerelease)

Changes since v1.2.2:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .editorconfig (ktsu[bot])
- Sync .runsettings (ktsu[bot])

## v1.2.2 (patch)

Changes since v1.2.1:

- Remove Copilot instructions document (matt-edmondson)

## v1.2.2-pre.1 (prerelease)

Changes since v1.2.1:

- Sync .editorconfig (ktsu[bot])

## v1.2.1 (patch)

Changes since v1.2.0:

- Update packages (matt-edmondson)
- Add LICENSE template (matt-edmondson)

## v1.2.1-pre.3 (prerelease)

Changes since v1.2.1-pre.2:

- Sync scripts\make-version.ps1 (ktsu[bot])
- Sync scripts\make-changelog.ps1 (ktsu[bot])

## v1.2.1-pre.2 (prerelease)

Changes since v1.2.1-pre.1:

- Sync scripts\make-version.ps1 (ktsu[bot])
- Sync scripts\make-changelog.ps1 (ktsu[bot])
- Sync .editorconfig (ktsu[bot])
- Sync .gitignore (ktsu[bot])
- Sync Directory.Build.targets (ktsu[bot])

## v1.2.1-pre.1 (prerelease)

Changes since v1.2.0:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.2.0 (minor)

Changes since v1.1.0:

- Apply new editorconfig (matt-edmondson)

## v1.1.1-pre.1 (prerelease)

Changes since v1.1.0:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.1.0 (minor)

Changes since v1.0.0:

- Make Create method public in ICredentialFactory\<T\> (matt-edmondson)
- Add mailmap (matt-edmondson)

## v1.0.0 (major)

- Add automation scripts for metadata and version management (matt-edmondson)
- Normalize paths and add JsonSerializer property (matt-edmondson)
- Update Directory.Build files with path normalization (matt-edmondson)
- Enhance CredentialCacheTests with new test methods (matt-edmondson)
- Refactor PersonaGUID and CredentialCache classes (matt-edmondson)
- Update project rules and add explicit analyzer rules (matt-edmondson)
- Reorganize and reformat copilot-instructions.md (matt-edmondson)
- Update build files with new properties and path normalization (matt-edmondson)
- Add CredentialCache test project and initial test cases (matt-edmondson)
- Enhance credential management and add documentation (matt-edmondson)
- Add Additional Best Practices to copilot-instructions.md (matt-edmondson)
- Add comprehensive project guidelines in copilot-instructions.md (matt-edmondson)
- Renamed metadata files (matt-edmondson)
- Replace LICENSE file with LICENSE.md and update copyright information (matt-edmondson)
- Update ktsu.AppDataStorage and ktsu.StrongPaths package references to latest versions (matt-edmondson)
- Update ktsu.StrongPaths package reference to version 1.1.30 (matt-edmondson)
- Update package references to latest versions (matt-edmondson)
- Renames to remove references to git (matt-edmondson)
- Add a way to register credential factories (matt-edmondson)
- Add credential factories (matt-edmondson)
- Update VERSION (matt-edmondson)
- Update VERSION (matt-edmondson)
- Initial commit (matt-edmondson)

## v1.0.0-pre.78 (prerelease)

Changes since v1.0.0-pre.77:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.0-pre.77 (prerelease)

No significant changes detected since v1.0.0-pre.76.

## v1.0.0-pre.76 (prerelease)

No significant changes detected since v1.0.0-pre.75.

## v1.0.0-pre.75 (prerelease)

Changes since v1.0.0-pre.74:

- Bump MSTest from 3.7.2 to 3.7.3 (dependabot[bot])

## v1.0.0-pre.74 (prerelease)

No significant changes detected since v1.0.0-pre.73.

## v1.0.0-pre.73 (prerelease)

No significant changes detected since v1.0.0-pre.72.

## v1.0.0-pre.72 (prerelease)

Changes since v1.0.0-pre.71:

- Bump MSTest from 3.7.1 to 3.7.2 (dependabot[bot])

## v1.0.0-pre.71 (prerelease)

Changes since v1.0.0-pre.70:

- Bump coverlet.collector from 6.0.3 to 6.0.4 (dependabot[bot])

## v1.0.0-pre.70 (prerelease)

No significant changes detected since v1.0.0-pre.69.

## v1.0.0-pre.69 (prerelease)

No significant changes detected since v1.0.0-pre.68.

## v1.0.0-pre.68 (prerelease)

Changes since v1.0.0-pre.67:

- Bump MSTest from 3.7.0 to 3.7.1 (dependabot[bot])

## v1.0.0-pre.67 (prerelease)

No significant changes detected since v1.0.0-pre.66.

## v1.0.0-pre.66 (prerelease)

Changes since v1.0.0-pre.65:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync scripts\make-version.ps1 (ktsu[bot])
- Sync scripts\make-changelog.ps1 (ktsu[bot])

## v1.0.0-pre.65 (prerelease)

No significant changes detected since v1.0.0-pre.64.

## v1.0.0-pre.64 (prerelease)

Changes since v1.0.0-pre.63:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.0-pre.63 (prerelease)

No significant changes detected since v1.0.0-pre.62.

## v1.0.0-pre.62 (prerelease)

Changes since v1.0.0-pre.61:

- Bump the ktsu group with 3 updates (dependabot[bot])
- Sync scripts\make-version.ps1 (ktsu[bot])
- Sync .mailmap (ktsu[bot])

## v1.0.0-pre.61 (prerelease)

Changes since v1.0.0-pre.60:

- Add mailmap (matt-edmondson)
- Add automation scripts for metadata and version management (matt-edmondson)

## v1.0.0-pre.60 (prerelease)

Changes since v1.0.0-pre.59:

- Bump the ktsu group with 3 updates (dependabot[bot])
- Bump coverlet.collector from 6.0.2 to 6.0.3 (dependabot[bot])
- Bump ktsu.StrongStrings from 1.2.25 to 1.2.26 in the ktsu group (dependabot[bot])

## v1.0.0-pre.59 (prerelease)

Changes since v1.0.0-alpha.58:

- Normalize paths and add JsonSerializer property (matt-edmondson)
- Update Directory.Build files with path normalization (matt-edmondson)
- Enhance CredentialCacheTests with new test methods (matt-edmondson)
- Refactor PersonaGUID and CredentialCache classes (matt-edmondson)
- Update project rules and add explicit analyzer rules (matt-edmondson)
- Reorganize and reformat copilot-instructions.md (matt-edmondson)
- Update build files with new properties and path normalization (matt-edmondson)
- Add CredentialCache test project and initial test cases (matt-edmondson)
- Enhance credential management and add documentation (matt-edmondson)
- Add Additional Best Practices to copilot-instructions.md (matt-edmondson)
- Add comprehensive project guidelines in copilot-instructions.md (matt-edmondson)
- Renamed metadata files (matt-edmondson)

## v1.0.0-alpha.58 (prerelease)

Changes since v1.0.0-alpha.57:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.0.0-alpha.57 (prerelease)

Changes since v1.0.0-alpha.56:

- Sync icon.png (ktsu[bot])

## v1.0.0-alpha.56 (prerelease)

Changes since v1.0.0-alpha.55:

- Sync Directory.Build.props (ktsu[bot])

## v1.0.0-alpha.55 (prerelease)

Changes since v1.0.0-alpha.54:

- Sync Directory.Build.props (ktsu[bot])

## v1.0.0-alpha.54 (prerelease)

Changes since v1.0.0-alpha.53:

- Sync Directory.Build.props (ktsu[bot])

## v1.0.0-alpha.53 (prerelease)

Changes since v1.0.0-alpha.52:

- Replace LICENSE file with LICENSE.md and update copyright information (matt-edmondson)

## v1.0.0-alpha.52 (prerelease)

Changes since v1.0.0-alpha.51:

- Sync Directory.Build.targets (ktsu[bot])

## v1.0.0-alpha.51 (prerelease)

Changes since v1.0.0-alpha.50:

- Sync Directory.Build.targets (ktsu[bot])
- Sync Directory.Build.targets (ktsu[bot])
- Sync Directory.Build.targets (ktsu[bot])
- Sync icon.png (ktsu[bot])
- Sync Directory.Build.props (ktsu[bot])
- Sync Directory.Build.targets (ktsu[bot])
- Sync Directory.Build.props (ktsu[bot])

## v1.0.0-alpha.50 (prerelease)

Changes since v1.0.0-alpha.49:

- Bump the ktsu group with 2 updates (dependabot[bot])

## v1.0.0-alpha.49 (prerelease)

Changes since v1.0.0-alpha.48:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.0.0-alpha.48 (prerelease)

Changes since v1.0.0-alpha.47:

- Bump the ktsu group with 3 updates (dependabot[bot])

## v1.0.0-alpha.47 (prerelease)

Changes since v1.0.0-alpha.46:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.0-alpha.46 (prerelease)

Changes since v1.0.0-alpha.45:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.0-alpha.45 (prerelease)

No significant changes detected since v1.0.0-alpha.44.

## v1.0.0-alpha.44 (prerelease)

No significant changes detected since v1.0.0-alpha.43.

## v1.0.0-alpha.43 (prerelease)

Changes since v1.0.0-alpha.42:

- Sync Directory.Build.targets (ktsu[bot])
- Sync Directory.Build.props (ktsu[bot])

## v1.0.0-alpha.42 (prerelease)

No significant changes detected since v1.0.0-alpha.41.

## v1.0.0-alpha.41 (prerelease)

Changes since v1.0.0-alpha.40:

- Sync Directory.Build.targets (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync Directory.Build.targets (ktsu[bot])
- Sync Directory.Build.props (ktsu[bot])
- Sync Directory.Build.props (ktsu[bot])
- Bump the ktsu group with 3 updates (dependabot[bot])
- Sync Directory.Build.targets (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.0-alpha.40 (prerelease)

Changes since v1.0.0-alpha.39:

- Update VERSION to 1.0.0-alpha.40 (matt-edmondson)

## v1.0.0-alpha.39 (prerelease)

Changes since v1.0.0-alpha.38:

- Update VERSION to 1.0.0-alpha.39 (matt-edmondson)

## v1.0.0-alpha.38 (prerelease)

Changes since v1.0.0-alpha.37:

- Update VERSION to 1.0.0-alpha.38 (matt-edmondson)

## v1.0.0-alpha.37 (prerelease)

Changes since v1.0.0-alpha.36:

- Update VERSION to 1.0.0-alpha.37 (matt-edmondson)

## v1.0.0-alpha.36 (prerelease)

Changes since v1.0.0-alpha.35:

- Update VERSION to 1.0.0-alpha.36 (matt-edmondson)

## v1.0.0-alpha.35 (prerelease)

Changes since v1.0.0-alpha.34:

- Update VERSION to 1.0.0-alpha.35 (matt-edmondson)

## v1.0.0-alpha.34 (prerelease)

Changes since v1.0.0-alpha.33:

- Update VERSION to 1.0.0-alpha.34 (matt-edmondson)

## v1.0.0-alpha.33 (prerelease)

Changes since v1.0.0-alpha.32:

- Update VERSION to 1.0.0-alpha.33 (matt-edmondson)

## v1.0.0-alpha.32 (prerelease)

Changes since v1.0.0-alpha.31:

- Update VERSION to 1.0.0-alpha.32 (matt-edmondson)

## v1.0.0-alpha.31 (prerelease)

Changes since v1.0.0-alpha.30:

- Update VERSION to 1.0.0-alpha.31 (matt-edmondson)

## v1.0.0-alpha.30 (prerelease)

Changes since v1.0.0-alpha.29:

- Update VERSION to 1.0.0-alpha.30 (matt-edmondson)

## v1.0.0-alpha.29 (prerelease)

Changes since v1.0.0-alpha.28:

- Update VERSION to 1.0.0-alpha.29 (matt-edmondson)
- Update ktsu.AppDataStorage and ktsu.StrongPaths package references to latest versions (matt-edmondson)

## v1.0.0-alpha.28 (prerelease)

Changes since v1.0.0-alpha.27:

- Update VERSION to 1.0.0-alpha.28 (matt-edmondson)
- Update ktsu.StrongPaths package reference to version 1.1.30 (matt-edmondson)

## v1.0.0-alpha.27 (prerelease)

Changes since v1.0.0-alpha.26:

- Update VERSION to 1.0.0-alpha.27 (matt-edmondson)
- Update package references to latest versions (matt-edmondson)

## v1.0.0-alpha.26 (prerelease)

Changes since v1.0.0-alpha.25:

- Update VERSION to 1.0.0-alpha.26 (matt-edmondson)

## v1.0.0-alpha.25 (prerelease)

Changes since v1.0.0-alpha.24:

- Update VERSION to 1.0.0-alpha.25 (matt-edmondson)

## v1.0.0-alpha.24 (prerelease)

Changes since v1.0.0-alpha.23:

- Update VERSION to 1.0.0-alpha.24 (matt-edmondson)

## v1.0.0-alpha.23 (prerelease)

Changes since v1.0.0-alpha.22:

- Update VERSION to 1.0.0-alpha.23 (matt-edmondson)

## v1.0.0-alpha.22 (prerelease)

Changes since v1.0.0-alpha.21:

- Update VERSION to 1.0.0-alpha.22 (matt-edmondson)

## v1.0.0-alpha.21 (prerelease)

Changes since v1.0.0-alpha.20:

- Update VERSION to 1.0.0-alpha.21 (matt-edmondson)

## v1.0.0-alpha.20 (prerelease)

Changes since v1.0.0-alpha.19:

- Update VERSION to 1.0.0-alpha.20 (matt-edmondson)

## v1.0.0-alpha.19 (prerelease)

Changes since v1.0.0-alpha.18:

- Update VERSION to 1.0.0-alpha.19 (matt-edmondson)

## v1.0.0-alpha.18 (prerelease)

Changes since v1.0.0-alpha.17:

- Update VERSION to 1.0.0-alpha.18 (matt-edmondson)

## v1.0.0-alpha.17 (prerelease)

Changes since v1.0.0-alpha.16:

- Update VERSION to 1.0.0-alpha.17 (matt-edmondson)

## v1.0.0-alpha.16 (prerelease)

Changes since v1.0.0-alpha.15:

- Update VERSION to 1.0.0-alpha.16 (matt-edmondson)

## v1.0.0-alpha.15 (prerelease)

Changes since v1.0.0-alpha.14:

- Update VERSION to 1.0.0-alpha.15 (matt-edmondson)

## v1.0.0-alpha.14 (prerelease)

Changes since v1.0.0-alpha.13:

- Update VERSION to 1.0.0-alpha.14 (matt-edmondson)

## v1.0.0-alpha.13 (prerelease)

Changes since v1.0.0-alpha.12:

- Update VERSION to 1.0.0-alpha.13 (matt-edmondson)

## v1.0.0-alpha.12 (prerelease)

Changes since v1.0.0-alpha.11:

- Update VERSION to 1.0.0-alpha.12 (matt-edmondson)

## v1.0.0-alpha.11 (prerelease)

Changes since v1.0.0-alpha.10:

- Update VERSION to 1.0.0-alpha.11 (matt-edmondson)

## v1.0.0-alpha.10 (prerelease)

Changes since v1.0.0-alpha.9:

- Update VERSION to 1.0.0-alpha.10 (matt-edmondson)

## v1.0.0-alpha.9 (prerelease)

Changes since v1.0.0-alpha.8:

- Update VERSION to 1.0.0-alpha.9 (matt-edmondson)

## v1.0.0-alpha.8 (prerelease)

Changes since v1.0.0-alpha.7:

- Update VERSION to 1.0.0-alpha.8 (matt-edmondson)

## v1.0.0-alpha.7 (prerelease)

Changes since v1.0.0-alpha.6:

- Update VERSION to 1.0.0-alpha.7 (matt-edmondson)

## v1.0.0-alpha.6 (prerelease)

Changes since v1.0.0-alpha.5:

- Update VERSION to 1.0.0-alpha.6 (matt-edmondson)

## v1.0.0-alpha.5 (prerelease)

Changes since v1.0.0-alpha.4:

- Update VERSION to 1.0.0-alpha.5 (matt-edmondson)
- Renames to remove references to git (matt-edmondson)

## v1.0.0-alpha.4 (prerelease)

Changes since v1.0.0-alpha.3:

- Update VERSION to 1.0.0-alpha.4 (matt-edmondson)
- Add a way to register credential factories (matt-edmondson)
- Add credential factories (matt-edmondson)

## v1.0.0-alpha.3 (prerelease)

Changes since v1.0.0-alpha.1:

- Update VERSION to 1.0.0-alpha.3 (matt-edmondson)
- Update VERSION (matt-edmondson)

## v1.0.0-alpha.1 (prerelease)

- Update VERSION to 1.0.0-alpha.1 (matt-edmondson)
- Update VERSION (matt-edmondson)
- Initial commit (matt-edmondson)

