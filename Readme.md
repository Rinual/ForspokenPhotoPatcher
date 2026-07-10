# **Forspoken Photo Mode Patcher**

A small Windows tool that patches *FORSPOKEN.exe* to enable Photo Mode at all times.  
It modifies one byte in the executable and creates a `.bak` backup automatically.

---

## **How to Use**
1. Download the latest release.
2. Run **ForspokenPhotoPatcher.exe**.
3. Drag your `FORSPOKEN.exe` into the window **or** click **Browse**.
4. Click **Patch Executable**.
5. If needed, click **Restore Original** to revert using the `.bak` file.

---

## **How to Build**
1. Install **.NET 9 SDK**.
2. Clone the repository:
   ```
   git clone https://github.com/Rinual/ForspokenPhotoPatcher.git
   ```
3. Build the project:
   ```
   dotnet build
   ```
4. The compiled app will be in:
   ```
   /bin/Debug/net9.0-windows/
   ```

---

## **Notes**
- Only patches the executable, nothing else.
- Safe: won’t modify anything if the expected pattern isn’t found.
- Backup is created automatically on first patch.

---
