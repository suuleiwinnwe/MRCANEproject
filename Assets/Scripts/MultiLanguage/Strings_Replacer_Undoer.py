import os
import shutil

def restore_file_from_text_backup(file_path, backup_directory):
    """
    Restore a file from the backup directory (saved as .txt) to its original location.
    """
    relative_path = os.path.relpath(file_path, start=os.path.dirname(backup_directory))
    backup_path = os.path.join(backup_directory, relative_path + ".txt")  # Look for .txt backup
    if os.path.exists(backup_path):
        shutil.copy2(backup_path, file_path)
        print(f"Restored: {file_path}")
    else:
        print(f"No backup found for: {file_path}")

def restore_files_in_directory(directory, backup_directory, included_files):
    """
    Restore files from the .txt backups in the backup directory to their original locations.
    Process only files in the included_files list.
    """
    for root, _, files in os.walk(directory):
        for file_name in files:
            if file_name.endswith('.cs') and file_name in included_files:
                file_path = os.path.join(root, file_name)
                restore_file_from_text_backup(file_path, backup_directory)

def main():
    # Determine paths dynamically
    current_script_path = os.path.abspath(__file__)
    multi_language_directory = os.path.dirname(current_script_path)
    scripts_directory = os.path.dirname(multi_language_directory)
    backup_directory = os.path.join(multi_language_directory, "Backup")

    included_files = [ # INCLUDE FILES HERE
        "TrickyScenarioTargetProcess.cs",
        "AdvancedSettingsMenu.cs",
        "MainMenu.cs",
        "QuestionSceneProcess.cs",
        "WayPointTutorial_Circle.cs",
        "WayPointTutorialProcess_Circle.cs",
        "WayPointTutorial_Walk.cs"
        ]

    restore_files_in_directory(scripts_directory, backup_directory, included_files)

if __name__ == "__main__":
    main()
