# InteractionForMRCANE
Preparation for MRCANE project

Overview
      This Unity module enhances the MR Cane app by adding multilingual support for visually impaired users. It integrates Google Translate and Text-  to-Speech (TTS) APIs to provide real-time translation and voice feedback across key scenes.

Features
  Supports eight languages: English, Turkish, Russian, Spanish, French, Arabic, Bengali, and Chinese

  Real-time UI translation and speech output using external APIs

  Modular and scalable architecture with centralized language management

  Scene persistence for selected language across Main Menu, Settings, Tutorial, and Layout Learner

Installation
  Clone the repository:

  git clone https://github.com/your-username/mr-cane-multilingual.git
  Open the project in Unity (version 6000.0.47f1 or later).
  
  Place your API keys in Resources/keys.json using the provided template.
  
  Start from the MainMenu.unity scene to test.


Core Scripts
  LanguageManager.cs: Controls language state and translations
  
  TTSManager.cs: Handles voice playback via TTS API
  
  TranslationService.cs: Performs async translation requests
  
  Scene updaters: Update UI dynamically based on selected language

Research and Development
  Designed secure API key handling and integration flow
  
  Investigated best practices for multilingual accessibility in Unity
  
  Debugged TTS playback in various scenes including Recorder Mode
  
  Conducted testing and implemented improvements across scenes

Contributors
  Ramses Sanchez – Project Coordination, API Integration
  
  Senanur Bilgin – Research, API Testing, Language Verification
  
  Daniil Nasadiuk – UI Implementation, Debugging

License
  This project is for academic use only. External services are used under their respective terms.

