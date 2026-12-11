# PlayFab Unity SDK - Installation Guide

This guide covers package installation, platform integrations, Unity and GDK dependencies, and verification for the `microsoft.playfab.sdk` Unity package.

## Requirements

| Requirement | Details |
|---|---|
| Unity 6 | Unity 6000.0 or later. |
| GDK 2604 or later | Required for Win64 and Xbox. |
| Console platform integration | PlayStation 5 and Switch 2 require access to the corresponding console SDK and PlayFab private repository. |
| PlayFab developer account | Create or select a title in [PlayFab Game Manager](https://developer.playfab.com). |

## Installation Methods

### Method 1: Install via Git URL

Use this method when Unity can access the public repository directly.

1. In Unity, open **Window > Package Manager**.
2. Select **+ > Install package from git URL...**.
3. Paste `https://github.com/PlayFab/PlayFabSDK_Unity.git`.
4. Click **Install**.

Unity resolves the package dependency on `com.unity.microsoft.gdk.discovery` automatically.

The `.git` suffix is required. If you paste `https://github.com/PlayFab/PlayFabSDK_Unity` without `.git`, Unity treats the value as a package name and reports it as invalid.

### Method 2: Install via Local Tarball

Use this method for offline environments or when you need a prebuilt `.tgz`.

1. Clone the repository:

   ```powershell
   git clone <repository-url>
   Set-Location <repository-directory>
   ```

2. Run the packaging script from the repository root:

   ```powershell
   .\packTarball.ps1
   ```

3. In Unity, open **Window > Package Manager**.
4. Select **+ > Install package from tarball...**.
5. Choose the generated `.tgz` file.

## PS5 and Nintendo Switch 2

Install the PlayFab Unity SDK using either method above, then clone the repository below for the desired platform and follow the setup instructions in the repository's README.md file. See [Request access for secured SDKs and samples](https://docs.xbox.com/services/playfab/sdks/request-access-for-sdks-samples) for instructions on how to gain access to those repositories.

| Platform | Repository |
|---|---|
| PlayStation 5 | [PlayFab.Unity.PlayStation](https://dev.azure.com/PlayFabPrivate/PS5/_git/PlayFab.Unity.PlayStation) |
| Nintendo Switch 2 | [PlayFab.Unity.Switch](https://dev.azure.com/PlayFabPrivate/Switch2/_git/PlayFab.Unity.Switch) |

## Unity Package Dependencies

| Package | Version | Required | Purpose |
|---|---|---|---|
| `com.unity.microsoft.gdk.discovery` | 1.1.0 or later | Yes, installed automatically | Finds installed GDK layouts so PlayFab editor tooling can copy native binaries. |
| `com.unity.microsoft.gdk` | 1.5.1 or later recommended | Optional | Required for XUser authentication and GDK-specific Unity APIs. |
| `com.unity.microsoft.gdk.tools` | 1.5.1 or later recommended | Optional | Helps configure Xbox/GDK project settings, including `MicrosoftGame.config`. |

Install the optional GDK packages separately when your project uses XUser authentication or targets Xbox.

For Party networking, voice, chat, lobby, or matchmaking setup, see [Party and Multiplayer Setup](PartyAndMultiplayer.md).

## GDK Binary Management

The SDK includes Unity editor tooling that copies native binaries from a selected GDK installation for Win64 and Xbox.

1. Open Unity after installing the package.
2. Select **PlayFab > Change GDK**.
3. Choose the GDK installation to use.

Use the same menu after installing a new GDK or when switching between multiple GDK installations.

## XGameRuntime Lifecycle

On Windows/GDK, initialize XGameRuntime before any PlayFab API:

```csharp
int hr = PlayFab.XGameRuntime.Initialize();
if (HRESULT.Failed(hr))
{
    Debug.LogError($"XGameRuntime initialization failed: 0x{hr:X8}");
    return;
}

PFResult result = PFServices.Initialize();
```

During shutdown, dispose PlayFab handles first, then uninitialize PlayFab, then uninitialize XGameRuntime:

```csharp
playerEntity?.Dispose();
serviceConfig?.Dispose();

await PFServices.UninitializeAsync();
PlayFab.XGameRuntime.Uninitialize();
```

## Verifying Installation

After installation, confirm:

| Check | Expected Result |
|---|---|
| Package Manager | **PlayFab SDK** (`microsoft.playfab.sdk`) appears in the installed package list. |
| Unity menu | **PlayFab > Change GDK** is available on supported editor platforms. |
| Console | No PlayFab assembly import errors or native plugin import errors appear. |
| Samples | Package samples can be imported from the PlayFab SDK package details page. |

## Package Contents

| Directory | Contents |
|---|---|
| `PlayFabAPI/` | Core, Services, Game Save, Multiplayer, and Party C# API layers. |
| `PlayFabTools/` | Editor tools for GDK binary discovery, copy, version selection, and plugin import settings. |
| `Samples~/` | Importable samples for Login, Game Save, Multiplayer, Party, and Party tests. |
| `Documents~/` | Public documentation. |

## Upgrading

- **Git URL installs:** Select the package in Package Manager and update to the desired revision.
- **Tarball installs:** Pull the latest repository changes, run `packTarball.ps1` again, then install the new `.tgz`.

For PS5 and Nintendo Switch 2, also select a compatible private repository revision and rerun its setup script.

### Upgrading from 3.x

Version 4.0.0 has these breaking changes:

- **`PlayFabMultiplayerManager.SetPlayer` keeps its own copy of the player entity.**
  - Call `SetPlayer` once. A second call throws `InvalidOperationException`.
  - The manager disposes only its copy. Dispose your own `PFPlayerEntity` when you no longer need it.
  - `Suspend()` releases the player. After `Resume()`, call `SetPlayer` again before the next network operation.
  - Call `Suspend()` before you uninitialize PlayFab services.
  - If the manager cannot copy the player entity, `SetPlayer` throws `ExternalException` with the HRESULT.

## Uninstalling

Remove **PlayFab SDK** from Package Manager. Unity may keep `com.unity.microsoft.gdk.discovery`, `com.unity.microsoft.gdk`, or `com.unity.microsoft.gdk.tools` if other packages still depend on them.

If you installed a PS5 or Nintendo Switch 2 integration, run the cleanup script found in the private repository for that platform as well.

## Installation Troubleshooting

| Issue | Resolution |
|---|---|
| GDK binaries are not loading | Verify GDK 2604 or later is installed, then use **PlayFab > Change GDK** to select it. |
| XUser APIs are missing | Install `com.unity.microsoft.gdk` and confirm `MICROSOFT_GDK_SUPPORT` is defined for the target platform. |
| Xbox configuration errors | Install `com.unity.microsoft.gdk.tools` and verify `MicrosoftGame.config` and sandbox setup. |
| Package does not resolve | Confirm Unity can reach `https://github.com/PlayFab/PlayFabSDK_Unity.git` and the Unity Package Manager registry. |

For runtime issues, see [Troubleshooting](Troubleshooting.md).
