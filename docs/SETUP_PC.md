# PC setup

1. Install **Git** and **Git LFS**, then run `git lfs install` once.
2. Install **Unity Hub**, then **Unity 6 LTS** with "Windows Build Support".
3. Install an IDE: **JetBrains Rider** (free for non-commercial) or **Visual Studio 2022 Community** with the "Game development with Unity" workload.
4. Clone the repo:
   ```
   git clone https://github.com/emirsultan1/aim-duel.git
   ```
5. In Unity Hub: **New project → Universal 3D (URP)**, location = a temp folder.
   Then copy its `Assets/`, `Packages/`, `ProjectSettings/` into the cloned repo
   (keep the existing `Assets/_Project` folder). Or: Hub → Add → open the repo folder
   directly and let Unity generate the missing folders.
6. Unity: **Edit → Project Settings → Editor → Asset Serialization = Force Text**
   and **Version Control = Visible Meta Files**.
7. Commit: `git add . && git commit -m "Unity project init" && git push`
