# Other

Unity-проект, работа с которым ведётся через Claude Code.

## Первая настройка на своём компьютере

1. Установить [Git LFS](https://git-lfs.com) и выполнить `git lfs install`.
2. Клонировать репозиторий:
   `git clone https://github.com/Alexandr-collab1/Other.git`
3. Если Unity-проект уже есть — скопировать в корень репозитория папки
   `Assets/`, `Packages/`, `ProjectSettings/` (без `Library/`, `Temp/`, `Logs/`).
   Если нет — в Unity Hub создать новый проект прямо в папке репозитория.
4. В Unity: *Edit → Project Settings → Editor*:
   - **Version Control → Mode:** Visible Meta Files
   - **Asset Serialization → Mode:** Force Text
5. Открыть проект в Unity Hub (*Add → Add project from disk*).
6. Закоммитить и запушить.

## Claude Code
- В облаке: claude.ai/code → выбрать репозиторий `Alexandr-collab1/Other`.
- Локально: установить Claude Code и запустить `claude` в папке репозитория.
- Правила для Claude — в `CLAUDE.md`.
