# Worklog (Athena Remastered)

Purpose: chronological record of every step, fix, investigation and decision in this repository (see `CLAUDE.md`, Rule #1). Earlier history (before 2026-11-22) is in `CHANGELOG.md` and the git log.

## Timeline

### 2027-01-02 — extension: DLL 2.0.0 source to GitHub (pull request)

- The owner approved: commit, push and a pull request from `feat/extension-2.0` to `main`. The DLL itself is not in the repo yet, and nothing was submitted to BattlEye.
- **Validation:** DLL rebuilt from a clean export of commit `d79f8e2`: SHA256 `8FDBEC92…4610`, the same file as the one tested in Arma.
- **Next:** after the merge, tag the source and make a pre-release with the DLL. Look into multiplayer before the request is sent.

### 2027-01-02 — extension: DLL 2.0.0 in Arma, test 6 (home network address)

- Owner's test, server and Arma both on the game PC, `host` set to that PC's own home network address: works, no message, no lag. Reported in words, no screenshot; the exact address was not mentioned.
- **Result:** tests 1 to 6 of DLL 2.0.0 passed (singleplayer, BattlEye off).
- **Still not tested:** a server on a second PC, multiplayer.

### 2027-01-02 — extension: DLL 2.0.0 in Arma, test 6 (home network address), changed

- The plan was a server on a second PC (the laptop). Not possible: the server can only run on the owner's game PC. The page the owner saw there did not come from the laptop; no server ran on it.
- **Changed test:** server and Arma both on the game PC, with `host` set to that PC's own home network address instead of `127.0.0.1`. This covers the address check and the connection in the DLL, not a real second PC or its firewall.
- **Not tested:** a server on a second PC.

### 2027-01-02 — extension: DLL 2.0.0 in Arma, test 5 (refused host)

- Owner's test with `host=8.8.8.8` in `AthenaServerSettings.txt` and the server running on the same PC: the "host is not allowed" message appears, Arma does not connect, no lag. Reported in words, no screenshot.
- **Next:** set the host back, then test a server on a second PC and multiplayer.

### 2027-01-02 — extension: DLL 2.0.0 in Arma, test 4 (normal order)

- Owner's test, server first, then Arma and a mission: works, no message, no lag. Reported in words, no screenshot; shots on the map were part of the test but not mentioned separately.
- **Result:** the four basic Arma tests of DLL 2.0.0 passed (singleplayer, BattlEye off).
- **Next:** a refused host in `AthenaServerSettings.txt`, then a server on a second PC and multiplayer.

### 2027-01-02 — extension: DLL 2.0.0 in Arma, test 3 (server closed and restarted during the mission)

- Owner's test, same mission: the message comes back after closing the server, Arma connects again by itself after the restart, no lag noticed. Reported in words, no screenshot.
- **Next:** normal order, server first and then Arma and a mission.

### 2027-01-02 — extension: DLL 2.0.0 in Arma, test 2 (server started during the mission)

- Owner's test, same mission as test 1: Arma connects by itself, the map works in the browser, no lag. Reported in words, no screenshot.
- **Next:** close the server during the mission and start it again.

### 2027-01-02 — extension: DLL 2.0.0 in Arma, test 1 (no server)

- Owner's test on the game PC, BattlEye off, test package `dll-2.0.0-test-1`, mission started without the server: the message appears with the correct path, no lag. Reported in words, no screenshot.
- **Next:** start the server during the same mission.

### 2027-01-02 — BattlEye: the DLL of March 2026 is still blocked

- The owner started v1.3.0 (DLL `3DE7F325…`, submitted in March 2026) with BattlEye on: still blocked. Reported in words, no screenshot or RPT.
- **Conclusion:** no silent approval. The new request stands on its own.
- **Next:** test DLL 2.0.0 in Arma with BattlEye off (test package `dll-2.0.0-test-1`).

### 2027-01-02 — extension: DLL 2.0.0 for the BattlEye request (branch `feat/extension-2.0`)

- The owner asked to prepare the final DLL of `docs/BATTLEYE_APPROVAL_PLAN.md`. He chose: this PC and the home network.
- **Changes:** `Extension/local_host.h` (new, accepts only loopback and private IPv4 addresses), `http_client.h` (no redirects, cookies or Windows login), `server_monitor.h` (pause after a hanging server), `json_builder.h` (only real numbers without quotes, control characters escaped), `dllmain.cpp` (`RVExtension`, wide paths, safe port, test calls only with `ATHENA_TEST_CALLS`), `config.h` / `AthenaServer.rc` (own version 2.0.0), `CMakeLists.txt` (`/Brepro`), `init.sqf` (message for a refused host), `AthenaServerSettings.txt` (explanation, `debug` removed: it did nothing).
- **Validation without Arma:** 19 scenarios with `Extension/test/test_server_down.cpp`, all as expected:
  - 200 puts without a server 0.01 ms; server start, stop and restart: connected again within 1 s, one slow call of 2.05 s when it stops
  - server that hangs on `put`: 3 calls of 7.8 s, then 30 s without blocking, then one attempt (v1.3.1 kept blocking); a good server started during the pause is used at once
  - `8.8.8.8` refused; 42 host settings checked, 0 wrong; port `abc` and `70000` fall back to 5000; redirect target got 0 requests
  - JSON of 22 messages identical to v1.3.1; 15 difficult values correct; a mission reaches the real server
  - two builds from different folders are identical: SHA256 `8FDBEC92…4610`, 297,472 bytes; imports only `WINHTTP.dll` and `KERNEL32.dll`
  - SQF balance: 33 files, 0 errors
- **Test package** `C:\AthenaRemastered-test\dll-2.0.0-test-1\`: v1.3.1 release with the new DLL, settings file and an unsigned PBO. Built from uncommitted source. The zip (SHA256 `F50C9CD7…407B`) is on the USB stick, equal by hash.
- **Not tested:** anything in Arma with this DLL, a server on a second PC, multiplayer. The tracked `AthenaServer_x64.zip` still holds the DLL of v1.3.1.

### 2027-01-02 — BattlEye: plan for a new approval request

- The owner asked for a plan to get the DLL approved by BattlEye. New: `docs/BATTLEYE_APPROVAL_PLAN.md`. Nothing submitted, no code changed.
- Checked: SITREP #00109, the BattlEye contact page and FAQ. The BI wiki refused our request (403); the owner sent screenshots of it. They confirm the route: upload the DLL, contact form, "Other requests", link in the message. The wiki says nothing about new versions, signing or a reply.
- Found: the request of March 2026 has a dead source link (404) and claims that don't match the code (host is configurable, the DLL also fetches requests, version 1.1.5 against 1.1.4.0 in the file).
- Checked in the v1.3.1 DLL: exports only the three `RVExtension*` functions, imports only `WINHTTP.dll` and `KERNEL32.dll`, contains no local paths, not code-signed.
- Compared our DLL with the wiki examples (owner's screenshots): same interface, except that ours has no `RVExtension` (single string call). The addon doesn't use it; added to the plan for the final DLL.
- Owner: BattlEye never replied to the request of March 2026. Decision: the final DLL may connect to this PC and the home network only.
- **First step:** test v1.3.0 (the submitted DLL) with BattlEye on.

### 2027-01-02 — release: v1.3.1 published (GitHub + Steam Workshop)

- **Signature checked** on the laptop: `.bisign` 13:20, PBO 13:11; the RSA signature matches this `athena.pbo`, and the key is the shipped `AthenaRemasteredKey.bikey`.
- **GitHub Release v1.3.1** published, tag on `4bff343`, Latest. Asset `AthenaRemastered-v1.3.1.zip` 49.5 MB, SHA256 `F84380C33F5881686A37844DF8B50D3653FFAF2D8AC9C69A2A1C1894AF299E54`, equal to the asset digest and to a public download. 182 files, all equal to the package.
- The zip script ended with exit 1 although the zip was good: it counted the entries again after closing the zip. Checked separately (182 entries, `unzip -t` OK) before the upload.
- **Steam Workshop:** the public data shows the new description (equal to `workshop_description.txt`) and the v1.3.1 change note. The preview image is now an in-game screenshot with the "server is not running" message; asked the owner if that is intended.
- **Still not tested:** multiplayer, and the path in the message for the Workshop folder in Arma.

### 2027-01-02 — release: v1.3.1 merged, package built, draft release

- The owner merged PR #24 (`4bff343`).
- **Release package** built from `4bff343`: `C:\AthenaRemastered-test\AthenaRemastered-Workshop-v1.3.1\` (181 files, PBO not signed yet).
  - All 33 files in `athena.pbo` are identical to the tested package; only packing timestamps differ. PBO SHA256 `467FCE19…7C62`, DLL `15D65457…9D8B` (the tested one).
  - The packaged server starts (UI 200, export status answers); the UI says 1.3.1 without a test label.
- **GitHub:** draft release `v1.3.1` with the notes from `.github/release-notes-template-v1.3.1.md`, target `4bff343`. Not public yet, no download attached. All links in the notes return 200.
- Copied to the USB stick as `AthenaRemastered-Workshop-v1.3.1` with both Workshop texts; all 181 files equal by hash.
- Signed by the owner with DS Utils on the stick: "1 file successfully signed" (photo). Not checked on the laptop yet.
- **Steam Workshop** item 3687225607 updated by the owner with the Publisher: 64 bit, "all signed", 113.8 MB, "The item was successfully published" (photos).

### 2027-01-02 — v1.3.1: docs finished, commit and pull request

- The owner asked to put v1.3.1 on GitHub.
- `README.md` (Latest Release, BattlEye line), `.github/release-notes-template-v1.3.1.md` (new), `CHANGELOG.md` (date 2027-01-02), `CLAUDE.md` (current version).
- Checked before the commit: author is SgtFoose, no secrets in the diff.
- Still to do after the merge: release build, signing on the game PC, GitHub release, Workshop update.

### 2027-01-02 — v1.3.1: Workshop texts prepared

- `workshop_changenote.txt`: rewritten for v1.3.1 (goes into **Change note**).
- `workshop_description.txt`: hint for a forgotten server under Quick Start; history now has v1.3.1 and v1.3.0, v1.2.1 is behind the CHANGELOG link. 7567 characters (Steam's limit: 8000), BBCode tags balanced.
- The date in the history is "January 2027" because the release day is not known yet. Nothing published.

### 2027-01-02 — v1.3.1: live test in Arma (test package 1, game PC)

- **Step 1, mission without the server:** the message appears in the game (owner's photo). Title, text and line breaks are right, and the full path of `AthenaRemastered.Server.exe` in the test folder is shown, wrapped over three lines and readable.
- **Step 2, server started during the same mission:** works (owner's photos). The addon connected by itself and showed "Loading map data for: Stratis". The browser (v1.3.1-test) says Connected, with 7 groups, 29 units, 3 vehicles and all map layers filled (2,635 road segments, 88,084 trees, 11,172 forest cells, 41 locations, 3,788 structures, 1,764 elevation cells).
- **Step 3, server closed during the mission:** works. The owner reports that the message comes back and that there is no lag.
- **Step 4, server started again during the same mission:** the owner reports that it reconnects by itself. Not reported separately: whether all units came back in the browser.
- **Lag without the server (the reason for this fix):** the owner confirms that there was no lag in step 1 either.
- **Step 5, normal order (server first, then Arma):** the owner reports that it works.
- **Result:** all five steps passed in singleplayer. The DLL in the repo zip is the tested one (SHA256 `15D65457…9D8B`), and no code changed after the test build.
- **Not tested:** multiplayer, and the path in the message for the Workshop folder (on the laptop the DLL returned the right path for a `!Workshop` folder).

### 2027-01-02 — v1.3.1: does the server check affect Athena Web 2?

- **Question (owner):** do the v1.3.1 changes get in the way of Athena Web 2, which has no DLL?
- **Result: no conflict found in a normal setup.** No code changed in this repo or in Web2 for this check.
  - Shared UI core: `Frontend/src/core` equals Web2's `ui/src/core` (`diff -rq`: only our `core-manifest.json` is extra). v1.3.1 does not touch it, so the one-way sync is unaffected.
  - Ports: Web2's bridge uses 3000 (up to 3008 when taken) and connects to Bus's relay on 28800; our DLL only calls port 5000, and only when our mod is loaded.
- **Validation (laptop, without Arma; Web2 bridge from source, new DLL, AR server with a separate map cache folder):**
  - bridge on 3000, no AR server: the DLL says `down`, 200 puts in 0.01 ms, the bridge keeps answering;
  - bridge on 3000 and AR server on 5000: a `put mission` reaches the AR server, both keep answering.
- **Known edge case, not fixed:** the bridge also answers `/api/game/exportstatus` with a `"phase"`. If someone sets `WEB_PORT=5000` (or points our DLL at the bridge's port), the DLL takes the bridge for the AR server and reports `up` (tested on port 5090). Not a default of either app.
- **Not tested:** our mod and Bus's mod loaded together. That was already unsupported (same addon name `athena`). Someone who plays with Web2 and leaves our mod on may now see "The Athena server is not running".

### 2027-01-02 — v1.3.1: no lag when the server is not running (branch `fix/server-not-running`)

- **Owner request:** Arma lags extremely when the player forgot to start the server EXE. Tell the player, including where the tool is, and don't lag until it runs.
- **Cause:** `init.sqf` waited for the DLL's `ping`, which only returns the configured host and port and never contacts the server. It always succeeded, so all exports started, and every `put`/`get` blocked Arma's main thread until it failed.
- **Measured on this laptop** (WinHTTP with the DLL's timeouts, nothing on port 5000): 2029 to 2108 ms per call. With a connect timeout of 100, 250 or 500 ms still 1883 to 2118 ms, so shorter timeouts are no solution.
- **Decision by the owner:** change the DLL and build it on this laptop, although that ends the BattlEye submission of March 2026 (new hash). `-noBE` stays needed, as before.
- **DLL:** new `Extension/server_monitor.h` (background check), `http_client.h` reports why a request failed, `dllmain.cpp` has the fast answer plus `status` and `serverpath`. `AthenaServer.rc` and `config.h` to 1.3.1 (the `.rc` still said 1.1.5).
- **Addon:** `init.sqf` waits for `status`, new `serverHint.sqf` (`ATH_fnc_ServerHint`) shows the message with the path, `monitorArma.sqf` and `monitorRequests.sqf` pause and resume when the server closes and returns.
- **Docs and version 1.3.1:** release checklist files, `CHANGELOG.md`, `CLAUDE.md`, `docs/USER_GUIDE.md`, `docs/BATTLEYE_REGISTRATION_AND_RELEASE.md`. README, release notes and Workshop texts follow after the test.
- **Built** with Visual Studio 2022 Build Tools (MSVC 14.44), installed by the owner. DLL 291,840 bytes, SHA256 `15D65457979CCEB8564E40F7772718BD6D99074EC6B02707EDE9DB0FC5BE9D8B`; `@AthenaRemastered/AthenaServer_x64.zip` holds this file.
- **Tested on this laptop without Arma** (all with `test_server_down.cpp`, own ports):
  - No server: 200 `put` calls take 0.01 ms in total. The old DLL takes 2.05 to 2.08 s per call (average and worst of 3).
  - Server started after 6 s: connected 0.9 s later (2.5 s in an earlier run). Server stopped: one call of 2.04 s, then no more blocking. Started again: connected 1.1 s later.
  - Another program on the port that answers 200 to everything: stays "down". HTTP 500 on `put`: stays "up".
  - Server hangs completely: three calls of about 8 s, then "down". **Known limit:** a server that still answers the check but hangs on `put` keeps blocking, as in older versions.
  - `serverpath` is right with spaces, `!`, `&`, `(` and accents, and empty when the EXE is missing. Unloading the DLL does not crash.
  - JSON of the old and new DLL is identical for 22 messages plus `ping`; a mission sent with `put` arrives in `/api/game/state`.
- **Found by these tests and fixed:** the background check reset the failure counter, so a server that hung on `put` never counted towards "down".
- Bracket check of all SQF files 0 errors, backend build and `tsc` clean.
- **Test package** `C:\AthenaRemastered-test\v1.3.1-test-1` (unsigned PBO, SHA256 `BCFEF097…`). Built from the uncommitted branch, so the UI label ends in `-dirty`.
- **Not verified:** everything in Arma itself: the lag, the message and its layout, connecting, and a server restart during a mission.
- New test program `Extension/test/test_server_down.cpp`: call times without a server, server stop and restart, and equal JSON from the old and the new DLL.

### 2026-12-31 — release: v1.3.0 published (GitHub + Steam Workshop)

- **Signature checked** on this laptop: `.bisign` 16:55 from the stick; its RSA signature matches the SHA-1 of this `athena.pbo`, and the key is the shipped `AthenaRemasteredKey.bikey`. Control: the old signature in the repo does not match.
- **GitHub Release v1.3.0** published, tag on `main` `f92e745`, Latest. Asset `AthenaRemastered-v1.3.0.zip` 49.5 MB, SHA256 `4E6EA8208DB26C32CD4C5A42477C8F58A2DF7DA9AA8EB32E8D8ED47F5458DC4F`, equal to the asset digest and to a public download. 182 files, all equal to the package.
- The first upload (still a draft) had empty notes: Git Bash rewrote `origin/main:path`. Fixed with `MSYS_NO_PATHCONV=1` before publishing. All links and images in the notes return 200.
- **Steam Workshop:** the public data shows the new description (equal to `workshop_description.txt`) and the v1.3.0 change note.
- The README link to v1.3.0 works now.
- Issue #16: posted the download links and closed it as completed.

### 2026-12-31 — GitHub cleanup, #22 merged, reply on issue #16

- The owner merged #21 (`e584552`) and #22 (`f92e745`). `main` holds everything for v1.3.0.
- **Cleanup at the owner's request:** removed the draft pre-releases `fog-of-war-test-2`, `-3` and `-4` (never public; the zips are kept in `C:\AthenaRemastered-test\`), and the merged branches `docs/whos-shooting` (`80a3fa1`), `feat/fog-of-war` (`5901632`), `feat/last-known-fade` (`9593095`), `fix/fire-control-katiba` (`3229cce`) and `release/v1.3.0` (`64c9657`). Only `main` and the public release v1.2.1 are left.
- Replied on #16: fog of war is merged and comes in v1.3.0, which is not downloadable yet. The issue stays open until the release.
- The v1.3.0 package was built again from `3229cce` (PBO SHA256 `103C74B4…`, unsigned). It replaces the package of `4656c20`.
- The owner chose to sign first and publish after that. Package copied to a USB stick with the Workshop change note and description as text files: 184 files, all hashes equal to the source.
- **Signed** by the owner with DS Utils: `.bisign` 16:55, PBO 16:45; the Publisher shows "all signed".
- **Steam Workshop** item 3687225607 updated at 16:59 ("The item was successfully published", 113.8 MB). Steam shows a notice that the item is hidden by default until its automatic content check is done. The owner chose the CBA menu photo as the preview image.
- The `.bisign` goes back to this laptop for the GitHub release (see above).

### 2026-12-31 — frontend: Katiba rifles no longer in Fire Control (branch `fix/fire-control-katiba`)

- **Fix:** `Frontend/src/extensions/projectileTracking.tsx` looked for the letters "at" anywhere in the weapon name. It now matches `AT`, `ATGM` and `HEAT` as separate name parts. The addon already dropped this check in 1.2.0, so the PBO does not change.
- Also gone from tracking by this: gatling guns and AT mines, which matched by accident.
- `CHANGELOG.md`, `README.md`, release notes and `workshop_changenote.txt` mention the fix.
- **Validation:** `tsc` and the production build, plus a quick check of the pattern against 11 weapon names. The owner chose to skip further testing and publish directly, so **not tested in the browser or in Arma**.
- The v1.3.0 release package is built again with this fix; the earlier one must not be used.

### 2026-12-31 — release: #21 merged, reply on issue #16

- The owner merged PR #21 (`e584552`). `main` holds everything of #18 to #21; no remote branch has unmerged work.
- Checked: the release page `v1.3.0` linked from the README still returns 404, and "Latest" on GitHub is v1.2.1. Both change when the v1.3.0 release is published.
- Replied on #16 at the owner's request: fog of war is finished and merged, v1.3.0 is not downloadable yet, and what is not tested. The issue stays open until the release.
- Open decision: fix the Katiba bug in Fire Control before signing v1.3.0, or later.

### 2026-12-31 — docs: "Who's Shooting" verified live and shown in the README (branch `docs/whos-shooting`)

- **Verified in Arma by the owner (test build 4, Stratis, firefight with 19 units):** units that fire get the red pulsing ring, WEST and EAST. The function had never been tested or shown before. Code: `useRecentShooterIds` (window 2200 ms, checked once per second, so 2 to 3 s after a shot).
- Screenshot `Images/Athena Remastered v1.3.0 Whos Shooting.jpg` in `README.md` (new part "Who's Shooting") and the v1.3.0 release notes; also mentioned in `workshop_description.txt` and `docs/USER_GUIDE.md`.
- **Bug found in the same screenshot:** Fire Control lists riflemen (`UNIT` / `TGT` / 0 s). Cause: `getProjectileProfile` in `Frontend/src/extensions/projectileTracking.tsx` looks for the letters `at` anywhere in the weapon name to find anti-tank weapons, and `arifle_Katiba_ACO_pointer_F` contains them (K-**at**-iba). The other weapons in the screenshot don't match. Not fixed yet; see the backlog.

### 2026-12-31 — release: v1.3.0 merged to `main`

- The owner merged PR #20 with a merge commit (`439a35a`); #18 and #19 closed with it. `main` is identical to `release/v1.3.0`, and both new images load from `main`.
- The release package was built from `4656c20`. After that only docs and an image changed, so the package matches `main`.
- **Next:** the owner signs the PBO on the game PC; then the GitHub release `v1.3.0` and the Workshop update.

### 2026-12-31 — release: v1.3.0 prepared (branch `release/v1.3.0`)

- **Owner request:** the new menu photo in the README and the GitHub release notes, the usual version bump, the version under "Latest Release" with a link, and the Workshop release notes.
- **Branch** `release/v1.3.0` starts from `feat/last-known-fade`, because PR #19 was not merged yet. Merging this one also brings in #18 and #19.
- **Version 1.3.0** in `Frontend/src/version.ts`, `Frontend/package.json` (+ lock root), `Backend/AthenaRemastered.Server.csproj`, `Extension/config.h` (source only; the shipped DLL is unchanged), `@AthenaRemastered/mod.cpp` and `meta.cpp`. `CLAUDE.md` still said v1.1.6.
- **Photo:** `Images/Athena Remastered v1.3.0 Fog of War Settings.jpg` (1600 px), taken by the owner with test build 4. The title bar with the profile name is cropped off and the photo metadata is gone. GUER "Within range" and 30 s are example values, so the caption says so. It replaces `Images/fog-of-war-addon-options.png`, which showed the old switches.
- **Second image from the owner:** `Images/Athena Remastered v1.3.0 All Sides Visible.jpg`, the Stratis map in test build 4 with other sides on "Always", in the README and the release notes. It still shows the test label `v1.2.1-test (38b3373)` in the sidebar. The player name on the map is already in the public v1.2.0 screenshot, so it was left in.
- **README:** v1.3.0 is on top under "Latest Release" and links to the release page; the guide part is now the section "Fog of War". The test build instructions are gone (they are still in `docs/USER_GUIDE.md`).
- **Other texts:** `CHANGELOG.md` 1.3.0, `.github/release-notes-template-v1.3.0.md`, `workshop_changenote.txt`, `workshop_description.txt` (v1.2.0 left the history; under Steam's 8000 characters), `docs/MISSION_SETTINGS.md`, `docs/USER_GUIDE.md`.
- **Corrected:** the texts blamed the lost map on pausing the game. The live measurement showed that an Esc pause does not stop the frames, so they now name the condition in the code: nothing received for more than 30 seconds.
- The texts say what is not tested in Arma: multiplayer, `description.ext`, the range modes, and Arma in the background for more than 30 s.
- **Release package** `C:\AthenaRemastered-test\AthenaRemastered-Workshop-v1.3.0` built from the release commit (the later commit changes only docs and an image): release build without test label, PBO **unsigned** (SHA256 `EE7310F6…`), DLL `3DE7F325…` unchanged, Workshop texts and `PUBLISH-INSTRUCTIONS.txt` included. Built with the commands of `publish.ps1 -Release`, outside the repo.
- **Validation** on a copy of the packaged server: 41 checks passed, 0 failed (pause, Arma closed, older addon, mission end, server restart, replay 11/11, end-to-end 13/13). `tsc` clean, SQF balance 32 files, 50 doc links and all images OK. **Not run in Arma:** this exact package; the live tests were done with test build 4.
- The link to the v1.3.0 release page works only after the owner publishes that release.

### 2026-12-31 — wrap-up: one pull request for the fog of war

- Owner wants to stop for today and merge. One pull request from `feat/last-known-fade` to `main`; it contains everything of #18 (`feat/fog-of-war`), so only this one has to be merged.
- Backlog: Map Style Ground / Pilot extended with what the original Athena Desktop shows; the open fog of war tests and the README screenshot added.
- The alt-tab test of test build 4 was not done; it is in the backlog.

### 2026-12-31 — backend: pause measured live in Arma (test build 4)

- Watched the game PC's server for 75 s (read-only, build `38b3373`) after the owner paused the mission with Esc. The mission stayed known and the map stayed.
- **Finding:** frames kept coming during the pause, 18-19 per 5 s, the normal rate. So an Esc pause does **not** stop `EachFrame`, and the earlier suspicion that such a pause caused the lost mission is wrong. This run therefore did not exercise the new pause handling.
- **Remaining suspects for the lost mission:** Arma without focus or minimised (alt-tab), or the server restarted during the mission; the browser keeps showing the old map data in both cases. Both are covered by the fix in the simulated tests, not yet seen in Arma.

### 2026-12-31 — fog of war: fade measured live in Arma (test build 3)

- The owner asked to watch along on the game PC's server over the LAN. Read-only: `GET /api/game/state` once per second for 40 s, and a screenshot of the page (`v1.2.1-test (ba71e94)`, Stratis, "last known position", memory time 30 s).
- **Verified:** a lost CIV contact kept its position while `lastKnownAge` rose evenly from 0.08 to 0.99 in 27 s, and was gone a second later. An EAST contact in sight stayed at age 0. An EAST contact that had expired came back when it was spotted again.
- **Test build 4 uploaded as a draft** (`fog-of-war-test-4` on `38b3373`, zip SHA256 `15D7E046…C85BD8`): 33 checks passed on the server from the extracted zip. The pause fix still has to be tested in Arma.

### 2026-12-31 — backend: recover a lost mission ("Connected to server - waiting for a mission")

- **Symptom (owner, test build 3):** the browser stays on the welcome screen while the server console shows a steady stream of `updateunit` / `updatevehicle` / `updateend`. The sidebar still lists Stratis map data (2,635 road segments), so the server had known the mission and expired it.
- **Cause:** the addon reports its mission once, at mission start. `ExpireStaleMission` clears it after 30 s without frames, and a restarted server never had it; later frames did not bring it back. Suspicion: the game was paused longer than 30 s (it is not verified that a paused game stops the `EachFrame` updates). Not caused by the fog of war: `init.sqf` and the expiry are the same as in v1.2.1.
- **Fix:** `GameStateService.RequestMissingMission`: frames without a known mission make the server queue a `mission` request, at most every 5 s. `monitorRequests.sqf` already handles it, so no change in the addon.
- **Validation:** simulated addon, server started halfway through a mission and a 36 s gap: mission, world and unit come back, asked for exactly once. The same restart test fails on build 3. Replay 11/11, Release build 0 warnings. **Not tested in Arma yet.**
- **Workaround in build 3:** restart the mission while the server keeps running. Confirmed by the owner: the map loads again.
- **Second step (owner: the pause problem has to be solved):** the map should not disappear during a pause at all.
  - `getMission.sqf` sends `missionend` when the mission display closes (`Unload` of IDD 46) and announces that with an extra argument of `mission`. `PutMissionEnd` clears the map right away.
  - `BroadcastService.IsArmaRunning`: a silent mission stays while Arma runs on the same PC, at most 30 minutes as a safety net. Arma closed, an older addon, or a server on another PC: 30 s as before, and the first step brings the map back.
- **Verified in Arma by the owner (build 3):** GUER on "Always" is shown, so a mode per side works; a lost EAST contact fades out ("ok works").
- **Validation of the second step:** Release build 0 warnings, `tsc` clean, SQF balance 32 files, 41 checks passed: pause of 38 s with a process named `arma3_x64` (map stays, continues without a new request), Arma closed and an older addon (gone after 30 s), mission end (empty right away, a late update does not bring it back), server restart, replay 11/11, end-to-end 13/13. In the first run the pause and closed checks did not run: port 5061 is blocked by `fetch`; repeated on 5071. **Not tested in Arma yet:** whether `Unload` of the mission display fires in every way a mission can end.
- **Test build 4** is made from this state: draft pre-release `fog-of-war-test-4`, notes in `.github/release-notes-fog-of-war-test-4.md`. Builds 2 and 3 stay on the releases page as drafts.

### 2026-12-31 — Fog of war test build 3: contents and release notes

- Owner request: put test build 3 on GitHub as a new draft pre-release next to build 2. Contents: the entry below. Notes: `.github/release-notes-fog-of-war-test-3.md`.
- **Package** `C:\AthenaRemastered-test\fog-of-war-test-3\AthenaRemastered-fog-of-war-test-3.zip` (51.9 MB, SHA256 `950EB596…98CD48`), built from `ba71e94`: PBO 32 files, **unsigned**, DLL `3DE7F325…` unchanged. Built with the commands of `publish.ps1`, in parallel and outside the repo, so the tracked `Server/wwwroot` stays untouched.
- **Validation** on the server from the extracted zip: end-to-end browser test 13/13, replay 11/11; same files as build 2 plus `TEST-INSTRUCTIONS.md`. **Not run in Arma yet.**
- **Failed first upload:** the owner only saw `TEST-INSTRUCTIONS.md` in the zip. `tar.exe` reads an argument starting with `@` as an archive name, so the script fell back to `./@AthenaRemastered`, and Windows Explorer hides entries starting with `./`. Rebuilt with .NET `ZipFile` and plain names, extracted with the Explorer engine: 182 files, all identical to the source. Lesson: check a package with Explorer (`Shell.Application`), not only with `tar`.
- GitHub **draft** pre-release `fog-of-war-test-3` on `ba71e94`; not public until the owner publishes it. Build 2 stays as it is.
- **Verified in Arma (photo from the owner):** the addon loads and Addon Options shows the four lists Show WEST / EAST / GUER / CIV, all on "Same as Show other sides". Values changed in build 2 were kept (other sides Always, range 0).
- **To verify in game:** whether a mode per side works, the fade, and `description.ext`. A new screenshot of the menu is needed for the README.

### 2026-12-31 — fog of war: fading contacts, a mode per side, stale-data check (branch `feat/last-known-fade`)

- **Owner feedback from the live test:** "last known position" works, but should fade out; the map must never show things that are gone; GUER units are missing on the Athena map; CIV is in Athena but not on the in-game map; players want options per side, and clear instructions about CBA_A3.
- **Fade:** `getUpdates.sqf` sends the used share of the memory time (0..1) as an extra argument of `updateunit` / `updatevehicle`; the backend passes it on as `lastKnownAge`; new `Frontend/src/extensions/lastKnownFade.tsx` lowers the opacity to 15%. `src/core/` and the DLL are unchanged.
- **Mode per side:** `ATH_visWest/East/Guer/Civ` (-1 = as `ATH_visOthers`). New `getVisibilityMode.sqf`, used by `filterVisible.sqf`, `getGroups.sqf` and `sendSettings.sqf`. In CBA the four checkboxes became lists; `ATH_show*` still works as a mission parameter. The VISIBILITY block shows sides that differ.
- **Stale data, reviewed:** a periodic check already existed (`BroadcastService`, every 5 s, clears everything after 30 s without frames), units and vehicles go after 3 missed frames, and a browser without a connection shows none. Added: the server also drops a contact whose memory time is over, in case the game's own loop is delayed.
- **GUER, explained:** in the end-to-end test GUER units arrive and are drawn in green. The owner then set "Show other sides" to Always in game (test build 2) and saw all units, GUER included. So nothing is broken in the chain; with the spotted modes the GUER units did not count as spotted yet (their `knowsAbout` value was not measured). Mission makers and players who always want to see friendly GUER can use the new `ATH_visGuer = 0`.
- **Related fix:** `getUnits.sqf` sent `side _x`, which turns CIV for captive or unconscious units; it now sends the side of the group, like the filter.
- **Docs:** "With or without CBA_A3" (when, why, options, limitations), the mode per side and the fade in `README.md`, `docs/MISSION_SETTINGS.md`, `docs/USER_GUIDE.md`, `CHANGELOG.md` and `CLAUDE.md`. The README screenshot still shows the old switches; a new one is needed after the next test build.
- **Validation:** Release build 0 warnings / 0 errors; `tsc -b` clean; `eslint` 9 errors, none in the files added or changed here except the 2 known ones in `App.tsx`; SQF balance 32 files OK; replay 11/11; settings of older addons still understood over SignalR; end-to-end test in a real browser 13/13 (all sides, fade, expiry, no flicker in 362 samples, map empty 31 s after the game stops). The first run failed 2 checks: a faded contact was briefly opaque when the map opened; fixed by registering the listener earlier. **Not run in Arma:** the fade, the mode per side and the CBA lists.

### 2026-12-31 — fog of war: first live test of test build 2 in Arma, approved for `main`

- **What:** the owner installed test build 2 (`248be0d`) on the game PC as a local mod, with the Workshop version unticked and BattlEye off. Singleplayer, Stratis, player on WEST, EAST units far away with a move order towards the player.
- **Verified in game (reported by the owner):**
  - The mod loads, the DLL connects ("backend server connected") and the map data of Stratis loads.
  - Distant EAST units are not on the map, and the ORBAT tab EAST lists no units. WEST units are shown.
  - An approaching EAST unit was first not on the map, even while the player watched it through binoculars. Later, as it came closer, it did appear.
- **Suspicion, not measured:** the binocular case is the detection threshold (`knowsAbout` still below 1.5 at that distance), not a bug. The owner was given a debug console watch line that lists distance, group and side `knowsAbout` per EAST unit.
- **Measured by the owner:** 703 m from the player to the static unit; an approaching quad at 508 m. The `knowsAbout` values were not reported, so the threshold is not confirmed yet.
- **In-game map (owner):** the approaching quad first shows up there as a purple circle with a purple question mark. Suspicion: a contact whose side or type the game has not identified yet. It then changed to a purple vehicle icon while Athena still did not show it. So the in-game map shows a contact earlier than Athena does with the default threshold of 1.5, and Athena did not give this one away early. At about 100 m it turned red on the in-game map and appeared in Athena at the same time.
- **Conclusion so far (one unit):** with 1.5, Athena follows the moment the game identifies the side. Advice: keep 1.5 as the default; a lower value would probably show the side too early. The `knowsAbout` value itself was not read, and 100 m may be late for players, so more measurements are welcome. Idea for later: show unidentified contacts as a neutral "?" marker.
- **Contact lost (owner):** with the player far away behind a hill, the unit stays on the in-game map and in Athena. Expected for mode 1 (spotted, live): a unit is shown for as long as the game knows it. How long that lasts was not measured. Open: does Athena keep following the live position while the in-game map holds the last known one? The code sends the live position in mode 1.
- **CBA Addon Options, verified with a screenshot:** with CBA_A3 loaded, the category "Athena Remastered" lists all 10 settings with the right defaults (own side Always, other sides When spotted (live position), My whole side, 1.5, 1000 m, 120 s, all sides allowed). They are on the SERVER tab; CLIENT is greyed out, as intended with `_isGlobal = 1`. Verified by the owner: after setting "Show other sides" to Always during the mission, Athena shows the EAST units while the in-game map shows none. Not verified yet: switching back, and the other modes. The original screenshot (8.5 MB, shows the profile name) stays uncommitted; a crop of only the menu is in the README as `Images/fog-of-war-addon-options.png`.
- **Docs (owner request):** seeing an enemy yourself is not always enough; Arma has to register it first. The owner compared this with the in-game map. Worded as "usually", because it is not verified that both use the same threshold.
- **Not verified yet:** the `knowsAbout` value at which units appear, and when they disappear again. The version label and the VISIBILITY block were not reported yet.
- **Checked in the code:** no hardcoded install paths in the extension, backend or addon; the DLL reads `AthenaServerSettings.txt` from its own folder, so an install on another drive is fine.
- **Decision (owner):** approved for `main`. Pull request from `feat/fog-of-war`; the owner merges. Not tested at that point: multiplayer, `description.ext`, switching back, and the modes last known position, range, spotted or range, and never.
- **Files:** `Images/fog-of-war-addon-options.png` (new), `README.md`, `docs/USER_GUIDE.md`, `docs/MISSION_SETTINGS.md`, `.github/release-notes-fog-of-war-test-2.md`, `WORKLOG.md`. Documentation only.

### 2026-12-31 — merge: `main` (PR #17, Migration Status) into `feat/fog-of-war`
- PR #17 merged by the owner (`2cb636b`). Conflicts in `README.md` (3) and `WORKLOG.md` (1) resolved: both sides kept, with the link to Migration Status and the Athena Web 2 advice added to the newer README text.
- Documentation only: the code is the same as in test build 2 (`248be0d`), so no new build is needed.

### 2026-12-31 — docs: Migration Status corrected (branch `docs/migration-status`, from `main`)
- Owner request: work on "Migration Status" for `main`. Read as the README section, not as a request to build a DLL-free Athena Remastered.
- **Finding:** the README announced an "in-progress" move to a DLL-free pipeline in four places, and "How It Works" described that pipeline as if it existed. It does not:
  - no migration code on any branch; the exporters in `@AthenaRemastered/addons/athena` all use `callExtension`
  - the DLL-free proof of concept (`fe3c75d`, 2026-04-02) was reverted on 2026-04-05 (`f3798c7`); that work continues as Athena Web 2
  - since 2026-11-22 the two are separate products, with the DLL features only in Athena Remastered
- Owner's explanation, now the core of the section: Athena Web 2 needs no DLL of its own because it depends on Bus's original Athena mod, whose DLL is approved by BattlEye. (Approval status from the owner; not checked separately.)
- `README.md`: Migration Status now says this and compares the two apps; "How It Works", the BattlEye note and Troubleshooting describe the DLL path only.
- `docs/BATTLEYE_REGISTRATION_AND_RELEASE.md`: the DLL-free release mode and its checks removed; the DLL gate is unchanged.
- **Open question for the owner:** `CHANGELOG.md` says for v1.1.5 that this DLL (`3DE7F325…`) was submitted to BattlEye, but every version after that says "Not Submitted" for the same file. The README only says the DLL is not approved. Changelog left as is.
- Validation: relative links and anchors in the changed docs, 0 broken. Text only, nothing to build.

### 2026-12-31 — docs: README with fog of war changelog and instructions
- Owner request: a detailed changelog and instructions in the README of `feat/fog-of-war`.
- `README.md`: new section "Next Version: Fog of War" (status, changelog, installing the test build, settings and modes, `description.ext` example, what to test). v1.2.1 is now a full list instead of one paragraph.
- Developer steps corrected:
  - the DLL has to be unpacked and the PBO packed first (neither is in the repository), and `-noBE` was missing
  - `launch.ps1` needs a first build and closes every `dotnet` process
  - the publish steps no longer ask for `athena.fixed.pbo`; v1.2.1 shipped only `athena.pbo`
- `CHANGELOG.md` (Unreleased): added the shots/kills/waypoints rules and the 2-second check.
- Validation: 48 relative links and anchors, 0 broken; the unpack and pack commands ran in a scratch copy (31 files packed). Not run: the resulting mod in Arma.

### 2026-12-31 — Fog of war test build 2: "spotted by" and detection threshold
- **Why:** GitHub issue #16 asks for detection by the player's **side** (`side player knowsAbout _unit >= 1.5`, "or a configurable threshold"). Test build 1 used the player's group at 0.5. The owner approved both settings and replacing the draft release of build 1.
- **New settings** (mission param or CBA, like the others):
  - `ATH_visSpottedBy`: 0 = whole side (new default), 1 = own group
  - `ATH_visThreshold`: `knowsAbout` 0..4, default 1.5. Replaces the script variable `ATHENA_SPOTTED_MIN`.
- Mission parameters: values above 4 are read as tenths (15 = 1.5), because `values[]` only takes whole numbers in Arma 3 (search summary of https://community.bistudio.com/wiki/param1, not tried in game).
- Units of the **own** side are always judged by the own group. Assumption: a side always knows its own units, so "spotted by my side" would show them all.
- `filterVisible.sqf`: knowledge = the higher of `player knowsAbout` and `side knowsAbout`. For "last known position" the other groups are represented by their leaders only, to limit the cost per pass. `ATHENA_VISDBG` now logs `groupKnows`, `sideKnows`, the threshold and `bySide`.
- `put settings` has two more values, [7] and [8] (`sendSettings.sqf`, `GameController.cs`, `GameState.cs`, `useAthenaHub.ts`). The VISIBILITY block names who has to spot and shows the threshold.
- Docs updated: `MISSION_SETTINGS.md`, `USER_GUIDE.md`, `CHANGELOG.md`, `CLAUDE.md`, `workshop_description.txt` (7527 characters), release notes renamed to `.github/release-notes-fog-of-war-test-2.md`.
- Reply posted on issue #16 as `SgtFoose` (owner's request): explains the v1.2.1 bug and that a test build is coming.
- **Validation on the dev laptop:**
  - `dotnet build` Release 0 warnings, 0 errors; `tsc -b` OK; `eslint` the same 2 known errors in `App.tsx`
  - replay 11/11 passed; `settings` with 3, 7 and 9 values checked over SignalR
  - 40 relative doc links, 0 broken; SQF bracket check 31 files OK
  - **The SQF has still not run in Arma.**
- **Test package** `C:\AthenaRemastered-test\fog-of-war-test-2\AthenaRemastered-fog-of-war-test-2.zip` (51.9 MB, SHA256 `1708EE43…F9EA7F`), built from `248be0d`:
  - UI label `v1.2.1-test (248be0d)`, PBO 31 files, **unsigned**, DLL `3DE7F325…` unchanged
  - server started from the extracted zip: 11/11 replay checks passed, the VISIBILITY block shows "when spotted by your side (live)" and "1.5 of 4"
  - tracked `Server/wwwroot` restored after `publish.ps1`
- To push with it: GitHub **draft** pre-release `fog-of-war-test-2` on `248be0d`, replacing the draft of build 1. Not public until the owner publishes it.
- **To verify in game**, on top of the list in the entry below: whether 1.5 feels right, and whether `side knowsAbout` is complete on a multiplayer client.

### 2026-12-31 — docs: user guide on GitHub + fog of war test build 1
- Owner approved the commit and a test build, and asked for detailed, up-to-date user instructions on GitHub.
- New `docs/USER_GUIDE.md`: install (Workshop / zip), start, tablets, first export, controls, fog of war, updating, test builds, troubleshooting, reporting. Controls checked against the code.
- `README.md`: links to the guides at the top. Outdated parts fixed:
  - "How It Works" described a DLL-free pipeline that does not exist
  - BattlEye notes still named v1.1.6 / v1.2.0
  - the zoom slider is on the right, and only groups in ORBAT are clickable
  - the "Next Release Preview" still pointed to v1.1.6 (removed)
- `.github/release-notes-fog-of-war-test-1.md`: notes for the test build (what's new, install, what to test, how to report).
- GitHub issue #16 (opened 2026-12-30) asks for the same feature. It proposes the knowledge of the whole **side** at `knowsAbout >= 1.5`; this build uses the player's **group** at 0.5. (Settled in test build 2, see above.)
- The active `gh` account on this laptop was not `SgtFoose`; every call uses the `SgtFoose` login explicitly.
- Validation: all relative links and anchors in `README.md` and both guides resolve.
- **Test package** `C:\AthenaRemastered-test\fog-of-war-test-1\AthenaRemastered-fog-of-war-test-1.zip` (51.9 MB, SHA256 `1E6D1E1A…3C3D73`), built from `f66a0ec` with `publish.ps1` + `pack-pbo.ps1`:
  - UI label `v1.2.1-test (f66a0ec)`, PBO 31 files, **unsigned** (the old `.bisign` is left out), DLL `3DE7F325…` unchanged
  - first zip had `./` in front of every entry, which Explorer can show wrongly; rebuilt without it
  - server started from the extracted zip: 11/11 replay checks passed, VISIBILITY block shown
  - tracked `Server/wwwroot` restored after `publish.ps1`
- Branch pushed; GitHub **draft** pre-release `fog-of-war-test-1` on `f66a0ec` with the zip. Not public until the owner publishes it. No Workshop update.

### 2026-12-31 — Fog of war: configurable unit visibility (branch `feat/fog-of-war`)
- **Request:** GitHub issue #16 (source confirmed by the owner afterwards; first logged as a Workshop request). The player is on EAST and wants to see only the EAST and GUER units they are aware of, asks how `description.ext` hides sides, and suggests a fog of war mode via mission params, CBA or the web UI.
- Checked against GitHub first (owner's question): the working tree equalled `main` `e2590cc`; only the local `main` pointer was 2 commits behind, now fast-forwarded.
- **Findings in v1.2.1:**
  - `ATH_showEast/Guer/Civ` only disabled the ORBAT tab (`serverSettings` is used in `Sidebar.tsx` only); the units stayed on the map
  - the params were documented only in a comment in `sendSettings.sqf`
  - the backend never dropped a unit the game stopped reporting, except on death
- **Owner decisions:** `description.ext` + optional CBA, browser stays read-only; live and last known position both offered; default = own side always, other sides live when spotted (changes the map for all current users).
- **SQF** (`@AthenaRemastered/addons/athena/`):
  - new `Mission/getVisibilitySettings.sqf` (param → CBA/script variable → default), `Mission/filterVisible.sqf` (the filter), `initSettings.sqf` (CBA Addon Options, called by CBA through `Extended_PreInit_EventHandlers` in `config.cpp`)
  - `monitorScope.sqf`: applies the filter, runs every 2 s instead of 5 s, resends changed settings; scope 64 is not filtered
  - `getUpdates.sqf`, `getUnits.sqf`: last known position instead of live data for lost contacts
  - `getVehicles.sqf`: hidden crew left out; `getGroups.sqf`: waypoints only for the own group and for sides with mode 0 (the plan only covered other sides; the own side follows the same rule, otherwise a waypoint reveals where a hidden friendly group is going)
  - `handleFired.sqf`, `handleKilled.sqf`: nothing reported about units whose live position is hidden
- **Backend:** `GameStateService.cs` removes units and vehicles missing for 3 frames, leaves out groups without visible members and units without a position, and shows "Unknown unit" for a victim it only knows by net id. `ServerSettings` extended (`GameState.cs`, `GameController.cs`); older addons that send 3 values still work.
- **Frontend (AR-owned files, no core change):** `components/VisibilityStatus.tsx` in the right panel, `ArServerSettings` in `adapter/useAthenaHub.ts`, `App.tsx`.
- **Docs:** new `docs/MISSION_SETTINGS.md`; updated `README.md`, `CHANGELOG.md` (Unreleased), `CLAUDE.md`, `.github/copilot-instructions.md`, `workshop_description.txt` (below the 8000-character limit; publish it only together with the new version).
- No DLL change. Version number not bumped yet (suggested: 1.3.0).
- **Validation on the dev laptop (no Arma here):**
  - `dotnet build "Athena Remastered.sln" -c Release`: 0 warnings, 0 errors; `tsc -b` and `vite build` OK
  - `eslint` on `App.tsx`, `adapter`, `components`: 2 `set-state-in-effect` errors in `App.tsx`, the same 2 as on `main`
  - replayed `put` calls against a temporary server (port 5055, own cache folder): 11/11 checks passed (a unit survives 2 missed frames, is gone after 3 with its vehicle, group and laze, and returns when spotted again); `settings` with 3 and 7 values and the kill name checked over SignalR
  - headless Edge screenshot: the VISIBILITY block shows the right text
  - SQF: only a bracket/string balance check (31 files OK). **The SQF has not run in Arma yet.**
- **To verify in game** (the Bohemia wiki blocks automated reading, so these rest on search summaries): `targetKnowledge` last-seen values, the detection threshold (`ATH_visThreshold` since test build 2), whether distant own-side units count as known, multiplayer with another player as group leader, `disableRemoteSensors`, and a server with CBA but without Athena. Tuning aid: `ATHENA_DEBUG_VIS` → `ATHENA_VISDBG` lines in the RPT.

### 2026-11-22 — release: v1.2.1 published (GitHub + Steam Workshop)
- PR #14 merged (`9d774cf`).
- Signing: the first `.bisign` the owner brought (16:34) was the v1.2.0 signature, older than the v1.2.1 PBO (20:01), so it was caught by its timestamp. After re-signing: `.bisign` 20:15. PBO hash on the stick = the release build.
- **GitHub Release v1.2.1** published from the converted v1.2.0 draft (v1.2.0 never got a GitHub release because it did not start in missions):
  - tag `v1.2.1` = `main` `9d774cf`, Latest
  - asset `AthenaRemastered-v1.2.1.zip` 49.5 MB, SHA256 `8B575A70ECC09001BE02A16BA9DF404FF6AB2FE5449687A2A05D4AE50D1A4A73`, which equals the asset digest
  - notes from `.github/release-notes-template-v1.2.1.md`
- **Steam Workshop** item 3687225607 updated with the Publisher ("The item was successfully published", 113.8 MB). Six cropped release screenshots put on the stick for the Workshop gallery. (The stick was gone when the trimmed description was ready; the owner takes it from GitHub after the merge.)
- Owner feedback: the Publisher description field only fits up to the v1.2.0 history (Steam limit 8000 characters; `workshop_description.txt` was 11,110). Fix (branch `docs/workshop-description-limit`):
  - version history = last two versions + CHANGELOG link
  - "How It Works" corrected (it described a DLL-free pipeline that does not exist)
  - BattlEye text de-duplicated
  - v1.2.0 block shortened
  - result: 7172 characters, Links & Credits included again
  - `CLAUDE.md` release checklist: signing (Reset list, timestamp check), GitHub Release steps, and the 8000-character Workshop rule

### 2026-11-22 — release: v1.2.1 hotfix prepared
- The owner approved the release after the live test. Not tested live: reconnect after the tablet screen was off (low risk).
- PR #13 had been merged with only the first perf commit. The later commits (init fix, tablet clock/reconnect, M5, test logs) were rebased onto `main` as branch `release/v1.2.1` (clean rebase, no conflicts).
- Version 1.2.1 in `Frontend/src/version.ts`, `Frontend/package.json` (+ lock root), `Backend/AthenaRemastered.Server.csproj`, `Extension/config.h` (source only; the shipped DLL is unchanged), `@AthenaRemastered/mod.cpp` and `meta.cpp`.
- Docs:
  - `CHANGELOG.md`: `[1.2.1] - 2026-11-22` hotfix note, plus Known Limitations (Bus mod conflict, first-shot HDG guess, zoomed-out icon blob)
  - `workshop_changenote.txt`: v1.2.1
  - `workshop_description.txt`: BattlEye line, a "do not combine with Bus's mod" note, and a v1.2.1 history block
  - `README.md`: v1.2.1 hotfix callout
  - `.github/release-notes-template-v1.2.1.md`: fixes on top, Bus-mod warning, troubleshooting row
- Release screenshots from the owner's iPad (live test, Malden), 4 of 6 unique shots:
  - `Images/Athena Remastered v1.2.1 Laser Cruise Missile.jpg`, `... Drone Laze Overview.jpg`, `... Fire Control.jpg`, `... ORBAT.jpg`
  - the Safari bar (clock, battery, LAN IP) cropped off; 1600 px JPEG q88, 240–460 KB each
  - added as a "Screenshots" section to the v1.2.1 release notes, with raw.githubusercontent `main` URLs (they work after the merge)
  - the shots still show the test label `v1.2.0-test (4ca0486)` in the sidebar
- Owner: testing done; push everything to GitHub, then the release and the Workshop. Branch `release/v1.2.1` pushed, PR #14 → `main`. Workshop package copied to `D:\AthenaRemastered-Workshop-v1.2.1` (PBO hash verified) for signing on the game PC.

### 2026-11-22 — 1.2.1: tablet projectile tracking (client clock), reconnect, M5 impact
- Owner: the PC browser shows every projectile, but the tablet needs F5 and often still shows none live; the Fire Control popup is missing.
- Headless check on this PC (server and browser share a clock): a simulated `Sh_155mm_AMOS` shot shows the track and the Fire Control panel (`Crew FREE HDG 57s`). The panel works; the tablet problem is clock-related.
- **Cause 1, client clock:** `projectileTracking.tsx` uses `Date.parse(ev.at)` (server clock) against `Date.now()` (device clock). A tablet clock a few seconds off makes every track look expired or not yet fired; the panel stays empty because it lists active tracks. This was already a backlog item (Safari vs Chrome drift).
- **Cause 2, reconnect:** the default `withAutomaticReconnect()` (0/2/10/30 s, then give up) left tablets disconnected after the screen had been off, until F5.
- Fixes (`Frontend/src/adapter/useAthenaHub.ts`, AR-only adapter, no core change):
  - `stampReceived`: `Fired` / `FiredImpact` get this device's receive time as `at`
  - endless reconnect policy (0, 1, 2, 4, 8 s, then every 10 s)
  - `onclose` restarts the start loop
  - `visibilitychange` reconnects as soon as the page is visible again
- **M5 impact:** `handleFired.sqf` also checks `CfgWeapons >> weapon >> artilleryLock`, plus a `230mm` name fallback, so `R_230mm_HE` starts the impact tracker.
- `CHANGELOG.md` 1.2.1 updated. Validation: `eslint` (useAthenaHub) clean, `tsc -b` OK.
- Live test of the full package `v1.2.0-test (4ca0486)` (server + UI + PBO; PC and iPad both show `4ca0486`):
  - iPad without F5: M4 Scorcher track and Fire Control panel shown live (`NightHawk FREE HDG`); the client-clock fix is confirmed
  - M4: after the first impact, shot 2's ETA matches the in-game Artillery Computer (2355 m, ETA 47 s), and the target is the real impact point (`4664,5294`) instead of the map-edge HDG guess; the impact correction is confirmed
  - M5 Sandstorm `R_230mm_HE`, same target (Artillery Computer: 2378 m, ETA 29 s):
    - shot 1 ETA 38 s (HDG 5000 m guess)
    - shot 2 ETA 26 s, with the target moved to the real impact point `4669,4960`
    - the weapon-`artilleryLock` fix works; `fired_impact` is now sent for the M5
    - 26 s is the measured time of flight of shot 1; the in-game 29 s is the computer's estimate (an earlier test measured 23 s vs. 28 s shown)
  - still open: reconnect after the tablet screen was off

### 2026-11-22 — CRITICAL: v1.2.0 never starts in a mission (main-menu guard) + Bus mod conflict
- Perf live test: the server received no PUTs at all. The owner's RPTs (copied to the USB drive) show for **Workshop v1.2.0** and the perf test PBO, inside the real mission `Editor Athena Remastered v1.1.7.Malden`:
  - `Athena Init: context is3DEN=false mainMenu=true missionDisplay=false missionName=Editor%20Athena%20Remastered%20v1%2e1%2e7`
  - `Athena Init: main menu, not starting`
- Cause: the PR #4 guard exited when the main menu display (IDD 0) was open. That display is still open while a real mission runs `postInit`, and IDD 46 does not exist yet, so Athena never started in any mission. The published v1.2.0 is broken for every user.
- The RPTs also explain earlier test results:
  - the 15:24 and 15:50 sessions loaded the **old** Workshop `athena.fixed.pbo` (no guard, no SQF fixes), not the test PBOs, which is why the duplicate shots persisted
  - the guard was never live-verified
  - the perf FPS measurement (17 FPS / CPU 68%) was taken while Athena was not running and is invalid
- Fix (`init.sqf`):
  - after the `is3DEN` check, `waitUntil { sleep 0.5; !isNull findDisplay 46 }`; the mission display only exists in a played mission (SP, editor preview, MP client), and in the main menu scene the script just waits
  - safety net: exit if IDD 0 is open and `missionName` contains "intro" (`introExp`, `Malden_intro`)
  - diag lines for the RPT
  - `CHANGELOG.md` 1.2.1: added as the first fix
- **Bus mod conflict:** the owner's launch line always loads `@Athena - An Arma 2nd Screen Application` together with AR. Both addons use the `athena` name and `\athena\` paths, so one overrides the other's scripts. Backlog: give AR its own addon name/prefix, and guard against a double init.
- Owner instructions never said to disable Bus's mod; AR's README/Workshop text also doesn't mention it (to add).
- **Live result, test PBO `9e8d06d`** (AR only, Bus mod off, `-noBE`, Play Scenario from Eden):
  - Athena connects; the iPad shows Malden live with 15 groups, 66 units and 15 vehicles
  - FPS 17 / GPU 23% / CPU 63%, vs. 17 FPS / CPU 76% without Athena: no measurable FPS cost with 66 units
  - the init fix and the 4 Hz throttle are confirmed
  - one `srifle_LRR_camo_F` shot = exactly **one** Recent Shots entry: the first live test with the new SQF actually loaded; the duplicate-shot fix is confirmed
  - crew labels confirmed live: M4 Scorchers show `D:` / `G:` / `C:` with the real crew names (`ParseCrew` fix); vehicles show Bus silhouettes (the v1.2.0 package server already includes them)
  - observation: at mid zoom the 80 px vehicle silhouettes are much larger than in the in-game map, overlap each other and cover unit labels around Saint Martin (M4 / Sandstorm / Sentinel). Candidate: zoom-dependent vehicle icon size.
  - movement at 4 Hz is "reasonably smooth". Owner wants a user option (smoother vs. FPS). Plan: client-side position interpolation (no game cost), plus a sidebar update-rate choice (2/4/10 Hz) sent to Arma through the request queue (`ATHENA_UPDATE_INTERVAL`).
  - icon size: fine zoomed in; zoomed out all blue merges into one blob. Plan: zoom-scaled vehicle silhouettes, unit name labels only above a zoom threshold.
  - M5 Sandstorm `R_230mm_HE` at Sainte Marie (in-game Artillery Computer: 1665 m, ETA 21 s):
    - direction correct; AR ETA 38 s, because `HDG` assumes the fixed 5000 m rocket range (curve: ~25 s at 1665 m, ~40 s at 5000 m)
    - no correction after impact, even after several shots at the same target: `fired_impact` evidently is not sent for the M5
    - cause: CfgAmmo `artilleryLock` is not set for `R_230mm_HE` (it is a CfgWeapons property), and none of the indirect-fire name patterns match `rockets_230mm_GAT` / `R_230mm_HE` / `12Rnd_230mm_rockets`
    - fix: also check the weapon's `artilleryLock` and rocket/230mm name patterns. The real ETA/range fix is projectile tracking v2.

### 2026-11-22 — 1.2.1: performance quick wins (Workshop community report)
- A community member (Mrakos) posted an FPS-slowdown analysis in the Workshop discussions. Checked each claim against the code:
  - **per-frame work: confirmed, the main cost.** `monitorArma.sqf` ran `MissionTime` + `MissionUpdates` + `updateend` in an `EachFrame` handler, with one blocking `callExtension` (synchronous HTTP to the local server) per tracked unit and vehicle, every frame.
  - **elevation loop: confirmed, worse than reported.** `getElevations.sqf` iterated every metre in X and Y and filtered with `mod` (~164M iterations on a 12.8 km map). It only runs during a world export.
  - **long-range raycast: partly.** `getUpdates.sqf` casts a 12 km `lineIntersectsSurfaces` ray, but only for units with the laser on and no `laserTarget`. Throttling the update rate covers it.
  - **debug logging on by default: confirmed** (`ATHENA_DEBUG_FIRED` default `true`).
  - **trees re-plotted on load: outdated.** Since 1.2.0 the map cache in `Documents\AthenaRemastered\MapCache` is reused.
- Fixes (branch `fix/perf-quick-wins`, stacked on `docs/readme-v1.2.0` / PR #12):
  - `monitorArma.sqf`: the `EachFrame` handler returns early until `ATH_nextUpdateTick`; updates run every `ATHENA_UPDATE_INTERVAL` s (default 0.25 = 4 Hz, like Bus's relay polling)
  - `World/getElevations.sqf`: loops step by the sample size; same sample points, including the stop edge
  - `Events/handleFired.sqf`: `ATHENA_DEBUG_FIRED` defaults to `false` (5 places)
  - `CHANGELOG.md`: new `[1.2.1] - Unreleased` section, crediting the reporter
- Validation:
  - a PowerShell replica of the old and new elevation loops gives identical point lists for 7 regions (incl. non-multiple start/stop and single-point regions)
  - the SQF itself needs a live test: an FPS comparison on a busy mission, plus a world export on a large map
- Test PBO: `D:\AthenaRemastered-1.2.1-perf-test\athena.pbo` (unsigned, `-noBE`, with `TEST-INSTRUCTIONS.txt`). Owner approved the push: branch pushed, PR #13 (base `docs/readme-v1.2.0`, retargets to `main` after #12 merges). A draft English reply to the Workshop thread was handed to the owner.

### 2026-11-22 — docs: README Latest Release for v1.2.0 with owner photos
- AR #11 and Web2 #12 merged; local `main` in both repos equals the published branch heads (`git diff` empty), and the merged branches were deleted.
- `README.md` "Latest Release" rewritten for v1.2.0: an intro on the classic Athena look, two photos side by side with a caption, a "What's new" list, and Workshop / GitHub Releases / CHANGELOG links. The v1.1.6 screenshots moved into a collapsible `<details>` block.
- Images from the owner's live-test phone photos (Malden):
  - `Images/Athena Remastered v1.2.0 Map.jpg` (Blanches / La Rivière)
  - `Images/Athena Remastered v1.2.0 Laser Projectile Tracking.jpg` (LASE ETA from Saint Martin)
  - re-encoded to 1000 px wide JPEG (q85, ~0.5 MB each); redrawing into a new bitmap drops the phone's EXIF metadata (location, device)
  - the photo with the old blue NATO squares was not used
- No real map cache on this machine, so clean screenshots could not be generated here; replace the photos with real screenshots later if wanted.
- Branch `docs/readme-v1.2.0` pushed, PR #12 → `main`.

### 2026-11-22 — Follow-up PR after an early merge
- AR #10 was merged before the last 7 commits were pushed (server dedupe, silhouettes, v1.2.0 release docs, logs), so `main` lacked code that shipped to the Workshop. Follow-up PR #11 → `main` brings `main` in line with the published v1.2.0 before the GitHub release is tagged.

### 2026-11-22 — release: v1.2.0 published to the Steam Workshop
- Owner signed `athena.pbo` with DS Utils on the game PC (Authority `AthenaRemasteredKey`):
  - the first attempts signed an old PBO in a Dropbox folder; DS Utils skips a second `athena.pbo` as a duplicate unless the list is reset
  - the final signature is on a copy of the release package in the owner's Downloads folder
  - DSCheckSignatures: "No error"
- Updated Workshop item 3687225607 with Arma 3 Tools Publisher: "Mod content structure seems to be valid", Extensions 64 bit, Signatures "all signed", 113.8 MB, "The item was successfully published".
- The change note was pasted into the **Description** field, which replaced the long Workshop page description. `workshop_description.txt` was updated for 1.2.0 (vehicle silhouettes, I-TGT, tablet layout, BattlEye status, v1.2.0 version history) so the owner can paste it back on the Workshop page (Edit title & description). The USB drive was at the game PC, so the owner takes the text from GitHub (branch `fix/fired-dedupe-header-label`) instead of D:.
- Pending:
  - the signed `athena.pbo` and `.bisign` back on D: → rebuild the GitHub release zip and replace the draft asset
  - merge AR #10 / Web2 #11
  - publish the GitHub release (tag `v1.2.0`)

### 2026-11-22 — release: v1.2.0 Workshop package on D:
- Release docs (commit `ba2cf17`):
  - `CHANGELOG.md`: `[1.2.0] - 2026-11-22`, with the live-test fixes (shots, crew labels, MLRS impact, silhouettes, status box, header label), Known Limitations and BattlEye status (DLL unchanged)
  - `.github/release-notes-template-v1.2.0.md` updated
  - `README.md`: Latest Release and BattlEye status for 1.2.0
  - `workshop_changenote.txt` rewritten for v1.2.0
  - `@AthenaRemastered/meta.cpp`: version 1.2.0 (was 1.1.6)
- Release build with `publish.ps1 -Release` (no `-test` label in the bundle, verified). Package `D:\AthenaRemastered-Workshop-v1.2.0`:
  - `@AthenaRemastered\` with the unsigned `addons\athena.pbo` (76.2 KB), `keys\AthenaRemasteredKey.bikey`, `mod.cpp`, `meta.cpp`, `AthenaServerSettings.txt`, `AthenaServer_x64.dll` (`3DE7F325…`, unchanged)
  - `Server\` without `.pdb`, `appsettings.Development.json` and `Logs`
  - `workshop-change-note-v1.2.0.txt` and `PUBLISH-INSTRUCTIONS.txt`: sign with DS Utils on the game PC, check with DSCheckSignatures, update Workshop item 3687225607 via Publisher
- D: housekeeping:
  - the owner had emptied D: on purpose; the items Claude restored from the recycle bin were not wanted
  - Claude's attempt to recycle them again was blocked by the auto-mode classifier; the owner tidies D: themselves
  - the signing key backup on D: stays available for step 2
- `.gitignore`: added `.env`, `.env/`, `.env.*` (`*.biprivatekey` was already ignored)
- Next: owner signs and publishes to the Workshop → Claude rebuilds the GitHub release zip with the signed PBO and updates the draft → owner merges AR #10 / Web2 #11 and publishes the release.

### 2026-11-22 — Live test 788d6f4: still two shots per shot; vehicles still squares
- Owner tested `v1.2.0-test (788d6f4)`; the footer confirms the new server. Results:
  - one `srifle_LRR_camo_F` shot still gave two Recent Shots entries
  - the vehicles were still blue squares
- Isolation: a single simulated `fired` PUT on this build gives exactly one feed entry (headless screenshot), and the DLL (`Extension/dllmain.cpp`, `put`) posts once per callExtension. So Arma sends two PUTs per shot. With the new PBO the projectile list guard should make that impossible, which strongly suggests the session still loaded the Workshop `athena.pbo` (1.1.6, FiredMan + Fired). To verify: the new PBO writes `Athena Init: context` lines to the RPT.
- **Server-side guard** (`Backend/Services/GameStateService.cs`):
  - new `IsDuplicateFired`: same shooter + weapon + muzzle + ammo + projectile string within 250 ms is dropped (40 ms when the projectile is null)
  - the feed is now correct whichever PBO is loaded
  - `vehicleId` is deliberately not part of the key
- **Vehicles:** core sync from Web2 (`dacfb3c`). Every vehicle is now a Bus silhouette; the NATO frames for drones, turrets, radars, MLRS and VLS are removed.

### 2026-11-22 — release: PBO signing prerequisites
- The owner's PC with Arma 3 Tools has been wiped. Searched this machine (`C:\Users`) and the owner's USB drive (`D:\`) for `*.biprivatekey`: none found, only the public `AthenaRemasteredKey.bikey`. The private key is gitignored by design (`.gitignore`: `*.biprivatekey`).
- Needed to sign:
  - Arma 3 Tools (Steam; `DSSignFile` / `DSCreateKey` in `Arma 3 Tools\DSSignFile\`)
  - the private key `AthenaRemasteredKey.biprivatekey`
  - Addon Builder is not needed: the PBO is packed with `pack-pbo.ps1`
- If the key is lost:
  - create a new pair with `DSCreateKey`
  - replace `@AthenaRemastered/keys/*.bikey` and the tracked `.bisign`
  - mention in the release notes that servers verifying signatures must swap the bikey
  - back up the new private key outside the repo
- Update: the owner has a backup of the private key on the USB drive (outside any repo). Verified it matches the shipped `keys/AthenaRemasteredKey.bikey`: same key name and identical 1024-bit RSA modulus (compared in memory, nothing printed or copied). This machine has no Steam/Arma 3 Tools, so signing happens with DSUtils/DSSignFile on the owner's game PC. Test packages rebuilt to D: (`af8de3b`, Web2 `dacfb3c`).

### 2026-11-22 — Core sync: map-data status box hides itself after loading
- Owner request (screenshot of "Loaded from cache" on Malden): hide the box. Shared-core change from Web2 (`c05c765`): `cached` / `complete` disappear after 4 s, while `exporting` stays visible. Synced with `sync-core-to-ar.ps1` (`components/ExportStatusOverlay.tsx`, `core-manifest.json`).
- Note: the owner's screenshot footer still showed `(e15e8a0)`, so that session ran the previous server build. The new `Server\` in `D:\@AthenaRemastered` must be started for the crew-label and version-label fixes.
- Owner approved the push: branch `fix/fired-dedupe-header-label` pushed, PR #10 → `main`.

### 2026-11-22 — Live test feedback on 1.2.0-test (e15e8a0): duplicate shots, "P:" crew labels, cut-off version label
- Owner tested `D:\@AthenaRemastered` on Malden. Results:
  - version label in the header cut off to "v1...."
  - vehicle labels unchanged (crew showed "P:")
  - one shot (`srifle_LRR_camo_F`, `B_408_Ball`) still gave two Recent Shots entries
  - Ground/Pilot map styles don't meet their purpose (added to the backlog)
  - **OK:** projectile tracking with a laser target works on Malden. The laser-guided shot from the NightHawk drone near Saint Martin was drawn as a dashed line to the laser spot with a counting-down `LASE ETA` label, and the active laze marker was shown.
  - **Not OK:** unguided rocket/artillery fire without a laze is still way off. Malden, battery at Saint Martin, firing north towards hill 344 north of Dorres. The in-game artillery computer showed range `2483` m and ETA 28 s. AR showed `HDG ETA 31s` with the predicted path running past Blanches to roughly twice that distance.
    - Cause (`Frontend/src/extensions/projectileTracking.tsx`): without a laze, waypoint or enemy in the fire direction, `estimateTarget` falls back to source `heading`. That places the impact at the profile's fixed `rangeM` along the fire azimuth (rockets 5000 m, artillery 9000 m, ship cannon 14000 m). The ETA comes from a fitted curve (`ballA * d^ballB`). Only after a shell lands does `fired_impact` correct later shots in the same direction, so the first shot of a fire mission is always wrong.
    - Planned fix: projectile tracking v2 (see backlog). Not part of this branch.
    - Owner data for this shot. M5 Sandstorm MLRS, `230 mm Rocket`, mode `2200m-2900m`. Artillery Computer: DIST 2411, DIR 17, ALT 140, ETA 28. Actual impact X 5057.54 Y 7858.39 Z 416.0, actual time of flight 23 s. AR showed ETA 31 s and drew the path to the 5000 m `HDG` point near Saint Jean.
    - Second bug found: `handleFired.sqf` treated any name containing "at" as guided. `rockets_230mm_GAT` therefore counted as a guided missile, the impact tracker never ran, and no `fired_impact` reached the map. Without it, even later rockets of the same fire mission were never corrected.
    - Fixed in this branch:
      - guided = "cruise" in the name, or (no `artilleryLock` and (seeker via `irLock`/`laserLock`/`airLock`/`nvLock`/`manualControl`, or "missile" in the name))
      - indirect fire = not guided and (`artilleryLock` = 1 or the old name list)
      - laser targets are still used for unguided fire through the frontend's `targetFromLazes`
      - test PBO repacked to `C:\AthenaRemastered-test` and `D:\@AthenaRemastered` (server unchanged)
- **Duplicate shots.** Backend → SignalR → frontend is a single path: one PUT gives one `Fired` broadcast, and `useAthenaHub` registers `conn.on('Fired')` once, without StrictMode. The duplicate comes from SQF: for on-foot shots, both the unit's `FiredMan` and its `Fired` handler run. The 1.2.0 guard (`setVariable` on the projectile) didn't stop it live. Fix:
  - `Mission/getUnits.sqf`: only `FiredMan` is added. It covers on-foot and vehicle-seat shots.
  - `Mission/getVehicles.sqf`: the vehicle `Fired` handler skips gunners that carry `ATHENA_EVENTS`, since their own `FiredMan` reports the shot. Gunners Athena doesn't track are still reported.
  - `Events/handleFired.sqf`: the safety net now remembers the last 64 projectile objects in `ATH_recentFiredProjectiles` (`in` compares by object reference) instead of a variable on the projectile.
- **"P:" crew labels.** The extension (`Extension/json_builder.h`) forwards every callExtension argument as a JSON string. A vehicle's crew list therefore arrives as the text `"[[\"2:345\",\"gunner\"]]"`. `GameController` only accepted a real JSON array, so in game `Crew` was always empty and the core labelled everyone "P:". The earlier simulation sent a real array, which is why it passed.
  - Fix: new `GameController.ParseCrew` accepts both forms.
  - The DLL is unchanged, so the BattlEye hash is preserved.
  - Side effect: the existing "remove vehicle when all crew are dead" logic in `GameStateService` now gets real data.
- **Version label.** Shared-core CSS fix from Web2 (`fix/header-version-label` @ `1c81c87`), synced with `sync-core-to-ar.ps1` (`styles/app.css`, `core-manifest.json`).
- Branch `fix/fired-dedupe-header-label`, stacked on `release/v1.2.0` (PR #9 open).
- Validation: `dotnet build -c Release` OK (0 warnings).
- Simulation (test build `878ff7e`, put API): `vehicle` with the crew sent as the string `[["2:10","gunner"],["2:11","commander"]]` → `/api/game/state` shows `crew` with both roles. Headless screenshot: the header shows `v1.2.0-test` and `Donate` in full. The duplicate-shot fix is SQF-only and needs the live test.
- Test package: the owner's D: drive (USB) was no longer present, so the complete mod folder is staged at `C:\AthenaRemastered-test\@AthenaRemastered`. Contents: new unsigned `athena.pbo`, DLL `3DE7F325…` unchanged, `Server\` test build `878ff7e`, and `TEST-INSTRUCTIONS.txt` explaining how to verify via the `FIRED PUT received` console line.
- The v1.2.0 draft release asset is now outdated; it will be rebuilt after these fixes are merged and the PBO is signed.
- D: drive back: `C:\AthenaRemastered-test\@AthenaRemastered` mirrored to `D:\@AthenaRemastered` (PBO hash and bundle SHA verified).
- Note: the test build label `878ff7e` refers to a pre-amend commit. Its code is identical to `23b75d6`; only `WORKLOG.md` differs.

### 2026-11-22 — PRs merged; test builds of main on D:
- Owner merged Web2 #8, #9 and AR #4–#8 (merge commits). Local `main` fast-forwarded in both repos (Web2 `d3278fb`, AR `e15e8a0`); merged local branches deleted.
- AR test package `D:\AthenaRemastered-test` (`v1.2.0-test (e15e8a0)`):
  - `publish.ps1` (test build, run via `powershell -NoProfile -ExecutionPolicy Bypass -File`), `publish/` mirrored to `Server\`; tracked `@AthenaRemastered/Server/wwwroot` restored afterwards.
  - `athena.pbo` packed from `@AthenaRemastered/addons/athena` with `pack-pbo.ps1` (28 files, 74.4 KB, unsigned; `-noBE` only).
  - `TEST-INSTRUCTIONS.txt` rewritten for PRs #4–#8 (main-menu guard, persistent map cache, Desktop forest cells, NATO markers, one feed entry per shot).
- Web2 test EXE `D:\AthenaWeb2-test\AthenaWeb.exe` (`v0.1.1-test (d3278fb)`): `npm --prefix ui run build` (no `ATHENA_RELEASE`), `robocopy ui\dist bridge\wwwroot /MIR`, pkg output straight to D:; tracked `bridge/wwwroot` restored so `bridge/dist` and the repo stay unchanged. `TEST-INSTRUCTIONS.txt` added.
- Validation: both builds exit 0; the embedded commit SHA was found in each bundle; `git status` clean in both repos.
- Pending: owner live test in Arma.

#### 2026-11-22 follow-up — Complete local mod folder on D:
- Owner asked for the latest AR including the UI on D:. Assembled `D:\@AthenaRemastered` so it can be loaded as a local mod (`-mod=D:\@AthenaRemastered`) without replacing Workshop files: test `athena.pbo` (unsigned, no `.bisign`), `keys\AthenaRemasteredKey.bikey`, `mod.cpp`, `AthenaServerSettings.txt`, `AthenaServer_x64.dll` extracted from `AthenaServer_x64.zip` (SHA256 `3DE7F325…1EE02`, the v1.1.5 BattlEye-submitted binary, unchanged) and `Server\` (test build `e15e8a0` with `wwwroot`). `TEST-INSTRUCTIONS.txt` explains the local-mod launch.
- Removing the older `D:\AthenaRemastered-test` was blocked by the tool's protected-path rule; it was left in place.

### 2026-11-22 — release: v1.2.0 GitHub Release prepared (draft)
- AR had no GitHub Releases or tags yet. Owner chose a v1.2.0 **draft** release: the live Arma test and PBO signing (key and DSSignFile are not on this machine) happen before publishing.
- Branch `release/v1.2.0` (renamed from the local `docs/log-test-builds`, so the D: log entry rides along).
- `.github/release-notes-template-v1.2.0.md`: end-user notes modelled on Web2's v0.1.1 template (install from zip as a local mod, start, first-time export, BattlEye `-noBE`, troubleshooting, SmartScreen, What's New, Known Limitations).
- `README.md`: the "Alternative" install section now describes the release zip instead of a standalone `AthenaRemastered.Server.exe` (the EXE needs its `wwwroot` next to it) and drops the unneeded `-filePatching`.
- Asset `AthenaRemastered-v1.2.0.zip` (49.5 MB, SHA256 `B18F2E01E4E43ED024D39D02A641B5CB3E3C630B88768D8BAD070AA788FD355A`), built from `e15e8a0` with `publish.ps1 -Release` (no `-test` label in the bundle, verified):
  - `@AthenaRemastered\` with `addons\athena.pbo` (packed with `pack-pbo.ps1`, **unsigned**), `keys\`, `mod.cpp`, `AthenaServerSettings.txt`, `AthenaServer_x64.dll`
  - `Server\` without `.pdb`, `appsettings.Development.json` and `Logs\`
  - tracked `@AthenaRemastered/Server/wwwroot` restored afterwards
- `CHANGELOG.md` keeps `[1.2.0] - Unreleased` until the release is published.
- Draft created (owner approved; `gh auth status`: SgtFoose): `gh release create v1.2.0 --draft --target main --notes-file .github/release-notes-template-v1.2.0.md <zip>`. Validation: `isDraft: true`, asset digest `sha256:b18f2e01…d355a` equals the local SHA256; no remote tag exists yet (created on publish).
- #### TODO before publishing
  - owner live test of the release zip in Arma
  - sign `athena.pbo` with the AthenaRemastered key (`athena.pbo.AthenaRemasteredKey.bisign`), rebuild the zip and replace the draft asset; compare the local SHA256 with the asset digest
  - set the CHANGELOG date, merge `release/v1.2.0`, then publish the draft (creates tag `v1.2.0` on `main`)
  - Workshop update (optional)
- Owner approved the push: branch `release/v1.2.0` pushed, PR #9 → `main`.

### 2026-11-22 — Pushed branches and opened stacked PRs
- Owner approved the push. `gh auth status`: SgtFoose; commit identity is the SgtFoose noreply address in both repos.
- Web2:
  - PR #8 `fix/version-label-overflow` → `main`
  - PR #9 `fix/vehicle-nato-markers` → `fix/version-label-overflow`
- AR:
  - PR #4 `fix/backend-startup-export-stale` → `main`
  - PR #5 `fix/vehicle-nato-markers` → #4
  - PR #6 `fix/persistent-map-cache` → #5
  - PR #7 `fix/forest-desktop-cache` → #6
  - PR #8 `fix/fired-feed-duplicates` → #7
- Merge in order (base first). GitHub retargets the next PR to `main` when its merged base branch is deleted.
- Still open: live checks with the test package `C:\AthenaRemastered-test` (`test (a93dde8)` + new PBO): one shot = one entry, Eden/main-menu guard RPT lines, cache reuse, forest density.
### 2026-11-22 — Recent Shots: one entry per shot, flat header icons
- **Owner report:** in AR, one shot creates two "Recent Shots" entries; the pistol icon looks childish.
- **Cause (duplicates):**
  - Units have both a `FiredMan` and a `Fired` handler (`Mission/getUnits.sqf`), and vehicles have their own `Fired` handler (`Mission/getVehicles.sqf`).
  - `Events/handleFired.sqf` meant to skip a projectile it had already reported (`ATHENA_FIRED_SENT`), but the `exitWith` sat inside `if (!isNull _projectile) then { ... }`. In SQF that only leaves the `then` block, so every shot was sent twice.
  - The frontend projectile layer already deduplicated, which hid the problem there; `EventFeed` did not.
- **Same bug found nearby:** `_pushCandidate` used `exitWith` inside `if (_applyGeometry) then { ... }`, so targets beyond `_maxRange` or behind the fire direction (dot < 0.1) were never rejected as target candidates. This possibly contributes to wrong projectile target estimates (see the projectile tracking backlog). The other `exitWith`s in the addon were checked; they are at script or function top level.
- **Fix** (branch `fix/fired-feed-duplicates`, stacked on `fix/forest-desktop-cache`):
  - `handleFired.sqf`: top-level `exitWith` for the duplicate guard; a reject flag for the geometry filter
  - `Frontend/src/components/EventFeed.tsx`: emoji ☠ / 🔫 replaced with flat inline-SVG line icons (crossed circle / reticle, `currentColor`); file header and doc comments added; `MAX_SHOTS_LISTED` constant
  - `CHANGELOG.md`: 1.2.0 Fixed/Changed
- **Validation:**
  - `npx eslint src/components/EventFeed.tsx` clean (the full lint run has 9 pre-existing errors elsewhere)
  - `publish.ps1` passed
  - Put-API simulation with two `fired` events: two entries, new icons render in the header colours
  - The SQF duplicate fix needs a live check in Arma: one shot should give one entry

### 2026-11-22 — Forest overlay: Bus 16 m cells from the Athena Desktop cache, no single-tree cells
- **Owner report (screenshots: Web2 on Tanoa vs AR v1.2.0-test on Malden):** AR's forest overlay is way too dense compared to Web2. Also "two finger pinch zoom is too slow" (device to be clarified: trackpad pinch vs tablet touch; same Leaflet settings in both apps via the shared core: `zoomSnap 0.1`, `zoomDelta 0.25`, `wheelPxPerZoomLevel 80`).
- **Cause:**
  - AR's `getForests.sqf` samples 150 m cells and counts trees within 75 m: level 1 = ≥1, 2 = ≥5, 3 = ≥15. The backend dropped only level 0, and the core draws every level below 3 as light forest. Almost every cell with one tree was painted green (Malden: 2512 of ~7300 cells).
  - Web2 instead shows Bus's own `Forests.txt` (16 m light/heavy cells).
- **Fix** (branch `fix/forest-desktop-cache`, stacked on `fix/persistent-map-cache`):
  - `Backend/Services/StaticAthenaCacheService.cs`: `LoadDesktopForests()` parses `Forests.txt` exactly like Web2's bridge: 16 m cells, `CellsLight` → level 2, `CellsHeavy` → level 3 (heavy wins), Y = worldSize − (yIdx + 1) × 16.
  - `Backend/Services/GameStateService.cs`: `ResolveDisplayForests()` prefers the Desktop cells and otherwise filters the in-game export to level ≥ 2 (`MinInGameForestLevel`). It is used when loading from MapCache and at `PutForestsComplete()`; the raw export is still cached unchanged.
  - Docs: `CHANGELOG.md` (1.2.0 Fixed), `CLAUDE.md` (forest source).
- **Pinch zoom:** the owner later reported that zoom is fast again on the tablet and with the mouse wheel in the browser. No code change. The likely cause of the earlier slowness is the map re-rendering while the export was still streaming (390k trees, structures); it is not reproducible now. If it returns, note the device and whether an export was running.
- **Validation:**
  - `dotnet build Backend -c Release` passed (0 warnings).
  - Simulation with `ATHENA_MAPCACHE_DIR` and a temporary fake Desktop `Forests.txt` (removed afterwards):
    - `deskworld` (1024 m) → `sampleSize=16`, cells `(0,1008,L2) (16,1008,L3) (32,928,L2) (48,960,L3)`, as expected
    - `filterworld` (MapCache only, levels 1/2/3/1) → `sampleSize=150`, cells `(150,0,L2) (300,0,L3)`

### 2026-11-22 — Map cache in Documents: no re-export after updates or new install folders
- **Owner report (photo, old build `299e25b`):** "Exporting world data…" again on game start (Roads 250…, Trees 3500…, Locations 122 OK). Request: both tools must check for cached maps when the game starts and not trigger a new render every time.
- **Findings:**
  - **Web2:** never exports by itself. Static layers come from the Athena Desktop cache (`Documents\Athena\Maps`), and `startMapExport` is only sent by the "Export World Data" button (`App.tsx` `handleRequestWorld` → `useAthenaHub.requestWorldExport`). No change needed.
  - **AR:** `PutWorldInfo()` already checks the cache and only queues missing parts. But `MapCacheService` stored the cache in `MapCache\` **beside the server EXE**, so every new folder (test packages, a moved EXE, possibly a Workshop update) started empty and re-exported the whole world.
- **Fix** (branch `fix/persistent-map-cache`, stacked on `fix/vehicle-nato-markers`):
  - `Backend/Services/MapCacheService.cs`:
    - cache root is `Documents\AthenaRemastered\MapCache` (override `ATHENA_MAPCACHE_DIR`; falls back to the EXE folder if Documents is unavailable), logged at startup
    - one-time migration copies a legacy EXE-side `MapCache` into the new root without overwriting existing files; the legacy folder is kept
  - Docs: `CHANGELOG.md` (1.2.0 Changed/Fixed), `CLAUDE.md` (AR map cache section), `publish.ps1` comment.
- **Validation:**
  - `dotnet build Backend -c Release` passed (0 warnings).
  - Simulation with a legacy cache for `testworld` next to the EXE and `ATHENA_MAPCACHE_DIR` set to an empty folder: log showed "Migrated 7 map cache file(s)". After `mission` + `world`, `/api/game/request` returned no export requests.
  - Control run without any cache: `roads, trees, forests, locations, structures, elevations` were queued.

### 2026-11-22 — Vehicle markers: upright NATO symbols, real crew seats (core sync) + test package
- **Owner report (v1.2.0-test, Malden):** "vehicle icons look weird". They showed as large tilted blue rectangles with a dot, with crew labelled `P:`. Root cause is in the shared core (details in Web2's WORKLOG):
  - the NATO `b_art` frame used for static naval turrets (Mk41 VLS, Mk45 Hammer) and SAM/AAA was rotated with the turret heading at 80 px
  - crew prefixes ignored the `fullCrew` seat sent by `getVehicles.sqf`
- Core sync from Web2 `94c4f28` (branch `fix/vehicle-nato-markers`, stacked on `fix/backend-startup-export-stale`, commit `a744c43`): `Frontend/src/core/components/AthenaMap.tsx` + `core-manifest.json`.
- Validation: put-API simulation against the published `test (a744c43)` server showed upright 48 px markers with `G:` labels for the UAV-AI gunners.
- **Test package:** `D:` no longer exists on this machine, so the package went to `C:\AthenaRemastered-test\`:
  - `Server\` is a copy of `publish\`: the backend fixes + this core fix, label `test (a744c43)`
  - `athena.pbo` packed with `pack-pbo.ps1` from `@AthenaRemastered/addons/athena`: Eden/main-menu guard, new map messages; unsigned, run with `-noBE`
  - The tracked `@AthenaRemastered/Server/wwwroot` that `publish.ps1` rewrites was restored afterwards.
- Owner photo afterwards: the header label `v1.2.0-test (299e25b)` still pushes "Donate" off screen. That is the old build from before the label fix (`299e25b`). The compact header label (`v1.2.0-test`) is in the new package (`test (a744c43)`), so there is nothing new to fix; the owner needs to run the new server.

### 2026-11-22 — Backend/SQF fixes: no startup world, stale mission expiry, honest map message, Eden/main-menu guard
- PR #3 (version 1.2.0 + build label) merged by the owner as `eac69b7`. The test build on `D:` (`1.2.0-test (299e25b)`) matches `main`'s code (0 files differ).
- **Owner live test of v1.2.0-test on Malden** (screenshot): new rendering works (coastline, contours, Bus colours, labels; forest semi-transparent). Remaining issues:
  - the forest is still AR's in-game 150 m grid → next item (forest from the Athena Desktop cache)
  - the long version label pushed "Donate" out of the header (horizontal scrollbar) → fixed in the core below
  - "Exporting world data…" on Malden: the test EXE on `D:` has its own empty `MapCache` next to the EXE, so a one-time re-export is expected
- **Owner observation: in the Eden editor (no mission started) AR connected and ran a full Stratis export** (roads, forests at 150 m, structures, locations, elevations, trees). It confirms the postInit runs outside real missions.
- **Correction of an earlier diagnosis:** the "repeated full export on every mission start" isn't real when AR's own `MapCache` is complete. `PutWorldInfo()` loads cached geometry and only queues exports for missing data. On every mission start, `getWorld.sqf` (cheap config reads) still showed "Rendering map … This may take a few minutes…", which was misleading. The ~16 FPS seen earlier on Malden likely had another cause.
- Changes (branch `fix/backend-startup-export-stale`):
  - `Backend/Services/GameStateService.cs`:
    - no world auto-load in the constructor; the unused `LoadCachedWorld()` was removed (61 lines)
    - new `ExpireStaleMission()` + `MissionStaleTimeout` (30 s). Frames (`PutUpdateEnd`) and `PutMission` refresh `_lastFrameUtc`. On expiry it clears mission/world/units/groups/vehicles/lazes/dead units, drains queued export requests, resets the export status to idle and broadcasts an empty frame.
  - `Backend/Services/BroadcastService.cs`: 5 s timer calls `ExpireStaleMission`; `IDisposable`.
  - `Frontend/src/adapter/useAthenaHub.ts`: `onreconnecting` → `connected=false` immediately.
  - `@AthenaRemastered/addons/athena/World/getWorld.sqf`: hint/systemChat now "Loading map data for X (cached maps load instantly)".
  - `@AthenaRemastered/addons/athena/init.sqf`:
    - exits when `is3DEN` (Eden editor) or when the main menu display (`findDisplay 0`) is open
    - logs `Athena Init: context is3DEN/mainMenu/missionDisplay/missionName` to the RPT
    - The main-menu check isn't an official Arma API, so verify it live via the RPT.
  - Core re-synced from Web2 (`459bc81`, `b2c5ae8`): header label truncation, compact header label `v1.2.0-test` with the full label in footer/tooltip.
- Validation:
  - `dotnet build` 0 warnings / 0 errors; `npm run build` passed
  - **Simulation** (AR backend + Vite + put API + Chrome DevTools screenshots):
    - mission live → after the last frame, the backend logged "No game frames for 34s; expiring mission 'Sim Op' on 'Stratis'", and the UI returned to the welcome screen
    - backend stopped while the page stayed open (no reload) → the header showed "Disconnected" within 10 s (previously only after all reconnect attempts, about 40 s or more)
    - A first attempt with a page reload didn't prove anything; redone with the page kept open.
  - First expiry test showed "Loading world data…" with zero counters on the welcome screen. Fixed by resetting the export status and draining the queued requests on expiry.
  - **Test PBO**: `pack-pbo.ps1` → `athena.pbo` (73.7 KB, prefix `athena`) containing the guard and the new message. It's unsigned; signing (DSSignFile, owner's private key) is needed for servers that verify signatures.

### 2026-11-22 — Version 1.2.0 (in development) + build label on test builds
- PR #2 (shared UI core) merged by the owner as `c1a790e`; branch deleted.
- **Test build for the owner**, built from `main` with `publish.ps1`:
  - first run of `publish.ps1` on the flattened layout: OK, 105.8 MB EXE; it skips the 2 non-existent wwwroot targets
  - smoke test: serves the new UI, SignalR negotiate 200
  - copied to `D:\AthenaRemastered-test\` (SHA256 `882C1830…`) with `TEST-INSTRUCTIONS.txt`
  - restored the tracked `@AthenaRemastered/Server/wwwroot` afterwards
- Owner feedback: the test build said **v1.1.6**, the same as the Workshop version. Owner decisions: version **1.2.0**, and all test builds show **version + test + commit** as standard, in both apps.
  - The owner's screenshot also showed "Disconnected / Connecting to server…"; asked whether it persists during a mission.
- Changes (branch `chore/version-1.2.0-build-label`):
  - Version 1.2.0 in all checklist files: `Frontend/src/version.ts`, `Frontend/package.json` (+ lock via `npm version`), `Backend/AthenaRemastered.Server.csproj`, `Extension/config.h`, `@AthenaRemastered/mod.cpp`. The DLL binary is not rebuilt yet (the shipped DLL is still 1.1.6).
  - `CHANGELOG.md`: `[1.2.0] - Unreleased` entry with a BattlEye Status section.
  - Build label: `Frontend/vite.config.ts` and new `Frontend/src/build-info.d.ts` copied from Web2 (identical); `appConfig.ts` exports `APP_BUILD` and `APP_BUILD_DATE`. Core re-synced from Web2 `a6f63ae` (`core/utils/version.ts`, `SidebarHeader`, `Sidebar` footer).
  - `publish.ps1`: new `-Release` switch (`ATHENA_RELEASE=1`); the default is a test build.
  - `CLAUDE.md` release checklist updated.
- Owner observation: **the UI stays "active" when the game or the server closes.** Causes (code reading):
  - server closes: `adapter/useAthenaHub.ts` sets `connected=false` only in `onclose`, which `withAutomaticReconnect()` fires only after all retries fail. There's no `onreconnecting` handler, so the UI keeps "Connected" and shows stale data.
  - game closes, server keeps running: the backend never clears the mission (no staleness timeout like Web2's live-world expiry), so `frame.mission` stays set and the UI stays live.
  - Added to the backlog. The "Disconnected" status in the owner's screenshot is still unclear; owner will check later.

### 2026-11-22 — Frontend: adopt the shared UI core from Athena Web 2 (Phase 2 step 2)
- PR #1 (layout flatten + process files) merged by the owner as `b640b5d`. Local `main` updated, branch deleted. New branch `feat/adopt-shared-core`.
- **Core copied** with Web2's `scripts/sync-core-to-ar.ps1` into `Frontend/src/core/`, with a manifest `core-manifest.json` (current source: Web2 commit `6476a24`). Re-syncs on this branch (after the Web2 fixes below) updated only the changed files (2, then 1), and the drift check passed (no hand edits in AR's core).
- **AR-specific files:**
  - `Frontend/src/appConfig.ts`: `API_BASE` (backend :5000), name/version from `version.ts`, `DONATE_URL` = PayPal.Me (the old `donate/?business=` link fails for this account), and `MAP_DATA` (same endpoints, `landmaskGridSize` 1024, **`landmaskRowOrder: 'north-first'`** because `StaticMapController` returns row 0 = north)
  - `CAPABILITIES`: lazes/projectiles/killFeed/waypointToggle on; relayMarkers and worldPicker off
  - `Frontend/src/adapter/useAthenaHub.ts`: AR's SignalR hook moved here (`git mv`); imports point at `core/types/game` and `appConfig`
  - `Frontend/src/extensions/projectileTracking.tsx` (new):
    - `ProjectileTrackingLayers` (laze + projectile prediction into the core's `athena-laze` / `athena-projectile` panes via `mapExtensions`)
    - `FireControlPanel` (`overlayExtensions`)
    - `useRecentShooterIds` (`pulseUnitIds`, `FIRING_PULSE_WINDOW_MS = 2200`)
    - Behaviour ported unchanged from AR's map code (via Web2 commit `966b6bc`) by a one-off assembly script (scratchpad, not committed). Known projectile bugs are kept for the v2 redesign.
  - `Frontend/src/App.tsx` rewritten as the AR composition: core + adapter + extension + `EventFeed` (right panel below the I-TGT panel).
    - **The map now only shows the world of a live mission** (`frame.mission`). The welcome screen shows until then, which fixes the visible part of "Malden shown while Arma is in the main menu". The backend still auto-loads the last world; that backend fix is separate.
- **Removed (superseded by the core):** `components/AthenaMap.tsx`, `components/Sidebar.tsx`, `hooks/useStaticMap.ts`, `hooks/useAthenaLibrary.ts`, `types/game.ts`, `App.css` (it had no selectors that aren't in `core/styles/app.css`).
- **Core gaps found and fixed in Web2** (one-way rule), then re-synced:
  - the core sidebar showed Web2's offline world picker ("select a map / use Athena Desktop") → new `CAPABILITIES.worldPicker` (AR: off, shows "Waiting for a mission")
  - AR's `/api/game/trees` returns **204 No Content** when empty, and the core parsed it as JSON → now treated as "no trees"
- Validation:
  - `npm run build` passed
  - **Live simulation without Arma**: AR backend (`dotnet run`, :5000) + Vite (:5174), game data sent through the real `POST /api/game/put` API (mission "Sim Op" on Stratis, world, time, group, unit with an active laser, a mortar `fired`). Screenshot through a Chrome DevTools script (scratchpad), because headless `--screenshot` captured at ~0.5 s; SignalR keeps the network busy, so `--virtual-time-budget` never settles.
  - Result:
    - welcome screen without a mission
    - with the mission: Connected, live Stratis, laze marker, projectile track "LASE ETA 16s", Fire Control row, Recent Shots in EVENTS, I-TGT panel, collapse buttons, AR toggles (Waypoints / Active Lazes / Projectile Tracking), no marker toggles
    - only remaining console output: the expected warning "No runtime tree data returned for Stratis"
  - ESLint (non-core files): 2 × `react-hooks/set-state-in-effect` in `App.tsx` (same pattern as Web2) and 1 × `react-refresh/only-export-components` in `extensions/projectileTracking.tsx` (hook and components in one file; affects dev hot reload only).
  - Not tested yet: live Arma with the real DLL and Athena Desktop terrain (no Arma on this machine). The owner should test before merge.
- Line endings: Git for Windows (`core.autocrlf`) warned "LF will be replaced by CRLF" on the copied core files. The sync manifest hashed raw bytes, so later checkouts would have flagged every core file as "modified in AR".
  - Fixed in Web2's sync script (`5a1c226`: CRLF→LF normalised hashing).
  - Re-ran with `-Force` to rewrite `core-manifest.json`: the old manifest flagged all 17 files (the false positive), **0 files were copied** (content identical), and only the manifest changed.
- Owner approved push + PR. Opened **PR #2** https://github.com/SgtFoose/AthenaRemastered/pull/2. It depends on Web2 PR #6, and should only be merged after the owner's live Arma test (rendering on a cached map, lazes/projectiles as before, collapsible menus, I-TGT, welcome screen in the main menu).

### 2026-11-22 — Process + layout: Claude Code setup and repo flatten (Phase 2 step 1 of the Web2 → AR UI core sync)
- Context: the owner moved development from GitHub Copilot to Claude Code (the same process as Athena Web 2) and asked to bring AR and Web2 in sync, including GitHub structure and releases. Plan: Web2 `docs/ui-core-sync.md` (merged in Web2 PR #5).
- **Repo layout flattened** (owner decision: "flatten, like Web2"), branch `chore/flatten-repo-layout`:
  - `git mv` of everything under `AthenaRemastered/` to the repo root: `@AthenaRemastered/`, `Backend/`, `Extension/`, `Frontend/`, `keys/`, `tools/`, `launch.ps1`, `pack-pbo.ps1`, `publish.ps1`. That's 426 renames with history kept.
  - Removed the duplicate root `@AthenaRemastered/` (4 tracked files: `AthenaServerSettings.txt`, `keys/AthenaRemasteredKey.bikey`, `meta.cpp`, `mod.cpp`). All four were byte-identical to the nested copies (checked with `git hash-object`).
  - Stopped tracking `publish/wwwroot` (170 build files): `git rm -r --cached`. They stay on disk; `publish/` was already in `.gitignore`.
  - `Athena Remastered.sln`: project path `AthenaRemastered\Backend\…` → `Backend\…`.
  - `.gitignore`:
    - dropped the nested-path rules
    - dropped the old blanket `@AthenaRemastered/Server/` ignore, which was meant for the removed duplicate; keeping it would have silently ignored new files in the now-canonical `Server/wwwroot`
    - root `@AthenaRemastered/` now uses the specific server-binary rules
  - `publish.ps1` wwwroot targets 6 → 4 (nested/root duplicates collapsed). Removed the old `'..\..\@AthenaRemastered\Server\wwwroot'` target, which pointed **outside** the repository.
  - Docs path references updated: `.github/copilot-instructions.md`, `.github/ISSUE_TEMPLATE/battleye_compatibility.md`, `README.md`, `docs/BATTLEYE_REGISTRATION_AND_RELEASE.md`, `docs/BATTLEYE_SUBMISSION_EMAIL.txt`. `workshop_description.txt` refers to the installed mod folder and is unchanged.
  - `launch.ps1`, `pack-pbo.ps1` and `tools/Get-AthenaDllMetadata.ps1` resolve paths relative to their own location, so no change was needed.
- **Process files added:**
  - `CLAUDE.md`: rules #1–#4, merged Copilot context, AR/Web2 relationship and one-way core sync, new layout, commands, release checklist
  - `WORKLOG.md` (this file)
- Validation:
  - `dotnet build "Athena Remastered.sln"` resolved `Backend\AthenaRemastered.Server.csproj` at the new path, but failed with `NETSDK1045`: this machine only has .NET SDK 8.0.428, and AR targets net9.0. Not caused by the move. Installing the .NET 9 SDK is a pending owner decision.
  - `Frontend`: `npm ci` + `npm run build` passed.
  - No untracked files after the build.
  - Owner approved installing the .NET 9 SDK: `winget install Microsoft.DotNet.SDK.9` → 9.0.321 (side by side with 8.0.428). `dotnet build "Athena Remastered.sln" -c Release` → **Build succeeded, 0 warnings, 0 errors** at the new layout. No untracked files after the build.
- Owner report: the tablet (iPad Safari) and the desktop browser aren't always in sync; Chrome does better than Safari. Candidate causes, to verify:
  - projectile timing compares the server timestamp `ev.at` with the client clock `Date.now()`, so iPad clock skew shifts or hides tracks
  - Safari throttles WebSockets/SignalR and timers more aggressively when the tab or screen is inactive
  - Added to the backlog.
- Owner: the **laze marker** is much better synced and more accurate than the projectile tracks. That fits the clock hypothesis: lazes are server positions drawn as-is in every frame, while projectile tracks are predicted on the client from server timestamp + client clock. Projectile v2's live position sampling makes tracks behave like lazes (real positions).
- Owner approved push + PR, the .NET 9 SDK and the same `main` protection as Web2:
  - pushed `chore/flatten-repo-layout` and opened **PR #1**: https://github.com/SgtFoose/AthenaRemastered/pull/1
  - **Ruleset:**
    - I created a new ruleset "Protect Main" (id 27841089) **without first checking the existing ones**. AR already had "Protect master" (id 27794307: PR required with **1 approval**, no deletion or force-push). Rulesets stack, so PR #1 showed `BLOCKED`, because authors can't approve their own PR.
    - Fix: updated the existing "Protect master" to 0 required approvals (same as Web2's decision) and deleted my duplicate.
    - Result: exactly one ruleset (deletion, non_fast_forward, pull_request approvals=0; admin bypass), and PR #1 `mergeStateStatus: CLEAN`.
    - Lesson: always list existing rulesets before creating one.

### 2026-11-22 — Live test findings (owner, AR v1.1.6 from Steam Workshop, Malden)
- **Startup map:** the backend auto-loads the last-used cached world in the `GameStateService` constructor (`LoadCachedWorld()`), so the UI shows Malden while Arma is still in the main menu, which looks like a stuck game. Planned: drop the auto-load and show the shared core's welcome screen.
- **Main menu:** `init.sqf` is a `postInit` function (`@AthenaRemastered/addons/athena/config.cpp`) with no main-menu guard, so it runs in the menu's background scene and triggers a world export there. Planned: main-menu guard (exact check to be verified live).
- **Repeated export:** `PutMission()` always queues a full `world` export, even for a cached world. On Malden: "Rendering map for: Malden — This may take a few minutes…" at ~16 FPS. Planned: skip the export when cached.
- **Old rendering:** huge square forest blocks, a stair-stepped coastline, sidebars that can't collapse, no I-TGT. These come with the shared core. The forest cell size and Y-flip also need fixing in the C# backend.
- **Projectile tracking:**
  - **M5 MLRS** (`rockets_230mm_GAT`): shots appear in Recent Shots, but there's no track.
  - **M4 Scorcher:** Lock FREE, Src HDG, ETA 5 s, target 5180,11729, with the track running straight north. It falls back to the hull heading because there's no target data.
  - **Mk6 mortar:** the first shot shows a trajectory; after its impact, later shots show none. **After an F5 page refresh new trajectories do appear.**
    - The frontend gets shots only via the live SignalR `Fired` push (`Frontend/src/hooks/useAthenaHub.ts:163`); there's no REST hydration. So F5 simply resets the `recentFired` / `recentFiredImpacts` state.
    - Conclusion: the backend and push work; accumulated client state blocks later shots.
    - Prime suspect: impact matching by shooter+weapon without a per-shot id (`Frontend/src/components/AthenaMap.tsx` `impactLookup`, "previous shot of the same fire mission"). Also the SQF fallback `nearestObjects [_shooterPos, [_ammo], 600]` in `Events/handleFired.sqf`, which can pick a previous shell. Exact line to confirm in a live test.
  - Code smell: the missile profile matches `includes('at')`.
  - Redesign approved: Web2 `docs/ui-core-sync.md` "Design: AR projectile tracking v2" (exact launch vector, physics prediction, live sampling, `Explode` impact, per-projectile id).

## Backlog

- [x] (2026-12-31, v1.3.0; not verified in Arma yet) Fire Control and projectile tracking treat the Katiba rifle as an anti-tank missile (2026-12-31): the `at` check in `getProjectileProfile` must match whole name parts and skip bullets (`B_...`). Repro: any firefight with EAST riflemen (Stratis, Station Mike-26); they appear in Fire Control with ETA 0 s.
- [ ] Fog of war: v1.3.0 is published (2026-12-31). Still to test in Arma: the Katiba fix in Fire Control, `description.ext`, multiplayer, the range modes, Arma in the background for more than 30 s, and a server restart during a mission.
- [x] (2026-12-31, v1.3.0) Fog of war: new photo of the CBA menu in the README, with the lists per side.
- [x] Install the .NET 9 SDK on the dev machine (done 2026-11-22, 9.0.321).
- [x] (2026-11-22, 1.2.1: events stamped with the device receive time) Safari vs Chrome sync drift on tablets. Projectile timing should not depend on the client clock: compute a server-clock offset or use server-relative times. Check SignalR reconnect/keep-alive behaviour on iOS Safari.
- [x] Adopt the shared UI core from Web2 with an AR adapter (SignalR) and `appConfig` (`landmaskRowOrder: 'north-first'`) (branch `feat/adopt-shared-core`, pending the owner's live test).
- [ ] Steam Workshop pages: align AR and Web2. Names differ ("Athena Remastered" vs "@AthenaWeb2"), Web2's tags are odd (Animation, Editor Extension, Equipment, Terrain; AR: Mechanics), and the description styles differ. Owner request 2026-11-22, screenshots from Arma 3 Publisher.
- [ ] Optional: offline world picker for AR (`CAPABILITIES.worldPicker`) over AR's cached worlds.
- [ ] Split `useRecentShooterIds` out of `extensions/projectileTracking.tsx` (react-refresh lint).
- [x] (2026-11-22, branch `fix/backend-startup-export-stale`) UI goes back to the welcome/disconnected state when the server or game stops:
  - frontend: handle SignalR `onreconnecting` → `connected=false`, `onreconnected` → true
  - backend: expire the live mission after N seconds without frames (like Web2's live-world timeout) and broadcast it
- [x] Backend: drop the startup world auto-load (2026-11-22).
- [~] SQF: main-menu guard in `init.sqf` (2026-11-22, is3DEN + findDisplay 0; verify live via the RPT).
- [x] Backend: skip the auto world export for cached worlds. It already did when MapCache was complete; the misleading "Rendering map" message was fixed (2026-11-22).
- [ ] Backend: forest cell size (16) + Y-flip fix (as in Web2's bridge).
- [ ] Projectile tracking v2 as an AR extension (fixes the MLRS/M4/mortar bugs). Live repro 2026-11-22: Malden, Saint Martin → hill 344, real range 2483 m vs. a fixed 5000 m `HDG` guess. Approach:
  - SQF: the existing impact tracker in `handleFired.sqf` (which already polls the shell every 0.1 s) also sends a `fired_track` put about once per second: projectile id, `getPosASL`, `velocity`.
  - Backend: relay `fired_track` as a SignalR event (no DLL change; the DLL forwards any put).
  - Frontend: draw the real shell position, and predict the impact from the latest position + velocity with a drag-free ballistic solve down to the terrain height. Use the elevation grid; Arma artillery shells have no air friction. Rockets become accurate after motor burnout (a few seconds).
  - Before the first track sample, show only the azimuth line without a fixed-range impact point or ETA, instead of a misleading `HDG` guess.
  - `fired_impact` stays the final correction.
- [x] Turn `ATHENA_DEBUG_FIRED` off by default (done 2026-11-22, branch `fix/perf-quick-wins`).
- [ ] GitHub: branch ruleset like Web2, a release-notes template, tag `v1.1.6`, GitHub Releases.
- [ ] README/About in Web2's structure.
- [ ] Rename AR's addon (CfgPatches `athena`, PBO prefix `\athena\`, `ATH_fnc_*`) so it can run next to Bus's Athena mod (Web2 users load both); guard `init.sqf` against a double start; document the conflict until then.
- [ ] Map Style Ground / Pilot rework (shared core, implemented in Web2 and synced; owner request 2026-11-22): **Ground** = height map for ground troops, **Pilot** = black-and-white height map (dark = low, light = high) so pilots see peaks and valleys at a glance. 2D is fine as is.
  - Asked again 2026-12-31: 2D is good, but Ground and Pilot make no sense as they are. Reference: Bus's original Athena Desktop, video "Athena - New Export Process" by bus, https://www.youtube.com/watch?v=HPmHO-DTrUo, at [8:40](https://www.youtube.com/watch?v=HPmHO-DTrUo&t=520s), [8:59](https://www.youtube.com/watch?v=HPmHO-DTrUo&t=539s) and [9:02](https://www.youtube.com/watch?v=HPmHO-DTrUo&t=542s). It has three Render Mode buttons: map, colour heights and greyscale heights.
  - **Ground (8:40):** solid colour bands per height with hard edges: green for low land, yellow for higher ground; the button suggests red for the highest. Roads (light brown), buildings (blue-grey), place names, the grid and light blue sea stay readable on top.
  - **Pilot (8:59, 9:02):** smooth greyscale without bands: near-black at sea level, white on the peaks. Thin light roads, dark green forest blocks, light blue sea with a darker edge along the coast.
  - The modes are `heatmap1` and `heatmap2` in `src/core/`, so the work starts in Athena Web 2.
