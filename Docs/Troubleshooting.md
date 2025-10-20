# Unity Project Troubleshooting

## DirectoryNotFoundException when opening the project
When Unity is unable to create files inside the `Library` folder during launch it shows a long list of `DirectoryNotFoundException` errors similar to:

```
Could not find a part of the path "...\\Library\\StateCache\\SceneView\\8c\\8cd7c613bf844de3b80696e27a479d5e.json"
```

This happens when Windows denies the editor permission to create nested folders in the project directory. The most frequent causes are:

1. **Very long folder paths** – Windows still applies a default maximum path length of 260 characters unless long paths are explicitly enabled. The sample path from the error already uses most of that limit.
2. **Working directly from OneDrive or other synced folders** – OneDrive temporarily virtualizes files and may block Unity from creating new directories inside `Library` while synchronization is in progress.
3. **Opening the project inside the extracted archive folder** – Windows prevents applications from writing inside a compressed folder tree.

### Fix

1. **Move the project to a short, local path.** Copy the entire repository to a folder such as `C:\\Unity\\app_campus`. Avoid Greek characters, spaces, or parentheses in the path when possible.
2. **Disable the Windows path-length limit (optional but recommended).**
   - Press `Win + R`, type `gpedit.msc`, and open the *Local Group Policy Editor*.
   - Navigate to **Local Computer Policy → Computer Configuration → Administrative Templates → System → Filesystem**.
   - Enable **"Enable Win32 long paths"**.
   - Restart Windows.
3. **If you must keep the project inside OneDrive**, mark the folder as *Always keep on this device* so the files stay fully local before launching Unity.
4. **Restart Unity.** It will rebuild the `Library` folder and remove all "missing script" errors once it can write to disk.

After Unity completes the reimport the menu scripts (such as `MainMenuUIManager`) will compile and the Maps interface will appear correctly.
