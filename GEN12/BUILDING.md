# Building from source

Requires Windows PowerShell 5.1, .NET 10 SDK, and SPT 4.1.6 with the dependencies listed in README.md.

From `GEN12`:

```powershell
.\BUILD_RELEASE.ps1 -SptRoot 'D:\SPT 4.1.6'
```

The build uses locally installed references, runs the C# response transformer regression suite, and creates `SocomMSGAGen12_v1.1.2_MSGA122_RevisionD1_SPT416.zip`. No dependency binaries are distributed in the source repository. The two Unity bundles are under `assets/bundles`.

Run `python tests/validate_release.py` and `python tests/validate_revision_d.py` for structural checks. After installing the compiled package and starting the server, run `TEST_PLAYER_RESPONSE.ps1` with the same SPT root for the independent HTTP check. Restart clients after changing configuration. See README for remaining validation limitations.
