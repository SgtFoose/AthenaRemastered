# Plan: BattlEye approval for `AthenaServer_x64.dll`

Goal: players can use Athena Remastered with BattlEye on. Written 2027-01-02, after v1.3.1. The release gate itself is in [BATTLEYE_REGISTRATION_AND_RELEASE.md](BATTLEYE_REGISTRATION_AND_RELEASE.md).

**Status 2027-01-02:** step 1 is done: the March DLL is still blocked. Step 2 is done: DLL 2.0.0 is built and tested without Arma. Step 3: six tests in Arma passed (singleplayer, BattlEye off); multiplayer and a server on a second PC are not tested. Nothing submitted yet.

## What we know

| Point | Source | Status |
|---|---|---|
| BattlEye blocks extensions that are not whitelisted, since Arma 3 1.46 | [SITREP #00109](https://dev.arma3.com/post/sitrep-00109) | verified (old, but official) |
| Ask through the web form or `support@battleye.com`, with the file name, a description and possibly a download link | SITREP #00109 | verified (old, but official) |
| The [contact form](https://www.battleye.com/contact/) has the category "Other requests" and no upload field | the page itself | verified 2027-01-02 |
| Use "Other requests" with a link to the DLL; after some time the extension "should be whitelisted" | [BI wiki, Extensions](https://community.bistudio.com/wiki/Extensions) | verified 2027-01-02 (owner's screenshot) |
| A "Blocked loading of file" message does not lead to a ban | [BattlEye FAQ](https://www.battleye.com/support/faq/) | verified 2027-01-02 |
| Every new DLL needs a new approval | our own assumption | not verified, ask BattlEye |
| A code-signing certificate helps | nothing found | unknown, ask BattlEye |
| How long it takes, and whether BattlEye replies at all | the wiki only says "after a certain time" and mentions no reply | unknown |

## What was wrong with the request of March 2026

BattlEye never replied to it (owner, 2027-01-02).

The text is in [BATTLEYE_SUBMISSION_EMAIL.txt](BATTLEYE_SUBMISSION_EMAIL.txt). Do not send it again as it is:

- The source link (`AthenaRemasteredPublic`) gives a 404 now. The code is public in this repository.
- It says "http://127.0.0.1:5000 only". In fact `AthenaServerSettings.txt` accepts any host and port.
- It says "outbound telemetry only". In fact the DLL also fetches export requests from the local server (`get request`). The addon accepts a fixed list of commands and never compiles text from the server as code.
- It says version 1.1.5, while the DLL itself says 1.1.4.0.
- The DLL was an attachment, without a download link.

## Steps

### 1. Test whether the March DLL is approved already
**Done 2027-01-02: still blocked** (v1.3.0 with BattlEye on, tested by the owner). So the new request stands on its own.

The addon folder of v1.3.0 holds the submitted DLL (SHA256 `3DE7F325…1EE02`). Start Arma with BattlEye **on** and that version, and look for `Blocked loading of file` in the BattlEye window and the RPT. No test result with BattlEye on is recorded after the submission, and BattlEye may approve without a reply.
- Loads: approval works, and the request for the new DLL can refer to it.
- Blocked: continue with step 2. Do the same test with v1.3.1 as a baseline.

### 2. Make a final DLL that can stay the same for a long time
**Done 2027-01-02, branch `feat/extension-2.0`.** DLL version 2.0.0, 297,472 bytes, SHA256 `8FDBEC92EEFACC729662AD878B4BE7A91B2F0DC0C909AD1DA6D85F751C894610`. Two builds from different folders gave this same file (MSVC 14.44.35207). All points below are in it.

- **Limit the host** to this PC and private network addresses, so "never contacts the internet" is true.
- **Remove the debug calls** `echo` and `puttest` from the release DLL (keep them in a test build).
- **Fix the known limit** that a server that hangs on `put` can block the game, otherwise it needs a new DLL later.
- **Give the DLL its own version number.** Now the release checklist raises it with every release, although the DLL often does not change.
- **Add `RVExtension`**, the basic entry point in the examples on the BI wiki. Our DLL only has `RVExtensionArgs`, which is enough for the addon, so this is for completeness: it lets `"AthenaServer" callExtension "version"` answer.
- **Reproducible build** (`/Brepro`), so that anyone with the same compiler can build the same file from the tagged source.
- Leave out anything that can be done in the addon or the server instead.

### 3. Test the final DLL with BattlEye off
- The DLL tests of v1.3.1, plus the host limit, and the five Arma steps of v1.3.1.
- Multiplayer, still untested. Check that a player can't show hidden units by changing their own settings, with and without CBA_A3 on the server. An anti-cheat reviewer will look at that first, because a map with all enemies is an advantage.

### 4. Put the DLL online
- Tag the source and make a GitHub pre-release with only the DLL, its SHA256, size and version, and a short technical description.
- Do not change or rebuild the DLL after this.

### 5. Send the request
The owner sends it through the contact form: topic "Other requests", subject "Arma extension whitelisting" (both from the BI wiki). Contents:
- file name, version, size, SHA256, direct download link, source link with the commit, Workshop link
- what it does, in a few sentences; who uses it
- exact behaviour: functions, one background thread, WinHTTP to the local server, files it reads (`AthenaServerSettings.txt`, whether the server EXE exists)
- what it does not do: no hooks, no injection, no reading of game memory, no execution of received code
- fog of war: other sides are hidden until spotted, and the mission or server decides
- two questions: does an update need a new approval, and does a signed DLL help?

### 6. Follow up
- Record the date and the reference in `WORKLOG.md`.
- Test with BattlEye on every two weeks, because a reply may never come.
- One reminder after about four weeks (our own choice; no official period found).

### 7. After the approval
- Run "Verification Steps After Allowlist" in the release document, in singleplayer and on a server with BattlEye.
- Release that exact DLL, and only then remove the `-noBE` notes from the README, user guide and Workshop page.
- Every later release reuses the same file. Check the SHA256 in the release checklist.

If BattlEye refuses or never answers: `-noBE` stays, and Athena Web 2 remains the option for servers with BattlEye.

## Decisions for the owner

1. Decided 2027-01-02: limit the host to this PC **and the home network**, because some players run the server on another PC.
2. Code-signing certificate: recommended not to buy one before BattlEye says that it helps.
3. Mention in the request that this is a remaster of Bus's Athena. `LICENSE` says that Bus's permission is still open.
