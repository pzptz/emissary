using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class AudioManager : Node
{
    // Audio stream player nodes
    private static AudioStreamPlayer _musicPlayer;
    private static AudioStreamPlayer _sfxPlayer;
    private static AudioStreamPlayer _generatedAudioPlayer;
    public static bool MusicLooping { get; set; } = true;

    // Default volume levels
    private const float DEFAULT_MUSIC_VOLUME_DB = -15.0f;
    private const float DEFAULT_SFX_VOLUME_DB = -12.5f;

    // Paths to audio files
    private const string MUSIC_PATH = "res://assets/music/";
    private const string SFX_PATH = "res://assets/sfx/";

    // Music tracks array
    private static readonly string[] MUSIC_TRACKS = { "void", "wandering_earth", "memories" };
    private static string _currentTrack = "";
    private static Random _random = new Random();

    // Called when the node enters the scene tree for the first time
    public override void _Ready()
    {
        // Initialize audio players
        _musicPlayer = new AudioStreamPlayer();
        _sfxPlayer = new AudioStreamPlayer();
        _generatedAudioPlayer = new AudioStreamPlayer();
        
        // Add them as children to this node
        AddChild(_musicPlayer);
        AddChild(_sfxPlayer);
        AddChild(_generatedAudioPlayer);
        
        // Set up initial properties
        _musicPlayer.VolumeDb = DEFAULT_MUSIC_VOLUME_DB;
        _sfxPlayer.VolumeDb = DEFAULT_SFX_VOLUME_DB;
        
        // Connect to the finished signal for looping
        _musicPlayer.Finished += OnMusicFinished;
        
        // Prevent music from pausing in dialogue
        ProcessMode = ProcessModeEnum.Always;
    }

    // Get current music volume in decibels
    public static float GetMusicVolume()
    {
        if (_musicPlayer != null) return _musicPlayer.VolumeDb;
        return DEFAULT_MUSIC_VOLUME_DB;
    }

    // Get current SFX volume in decibels
    public static float GetSfxVolume()
    {
        if (_sfxPlayer != null) return _sfxPlayer.VolumeDb;
        return DEFAULT_SFX_VOLUME_DB;
    }

    // Method to restart the currently playing music
    public static void Replay()
    {
        if (_musicPlayer.Stream != null)
        {
            // Seek to the beginning (position 0)
            _musicPlayer.Seek(0);
            
            // Start playing if it's not already playing
            if (!_musicPlayer.Playing)
            {
                _musicPlayer.Play();
            }
            
            GD.Print("Music replayed from beginning");
        }
    }

    private static bool _isLevel2 = false;

    private void OnMusicFinished()
    {
        if (MusicLooping)
        {
            if (_isLevel2)
            {
                // Replay the same custom track
                _musicPlayer.Play();
            }
            else
            {
                // Play a different random track from normal rotation
                PlayMusic();
            }
        }
    }

    public static void PlayMusic(string specificTrack = null)
    {
        MusicLooping = true;
        
        string selectedTrack;
        
        // Play custom music for level2
        if (!string.IsNullOrEmpty(specificTrack))
        {
            selectedTrack = specificTrack;
            _currentTrack = selectedTrack;
            _isLevel2 = true;
        }
        else
        {
            _isLevel2 = false;
            
            // Get available tracks (all except the current one)
            var availableTracks = MUSIC_TRACKS.Where(track => track != _currentTrack).ToList();
            
            // Select a random track from available ones
            selectedTrack = availableTracks[_random.Next(availableTracks.Count)];
            _currentTrack = selectedTrack;
        }
        
        string filename = selectedTrack + ".wav";
        string fullPath = MUSIC_PATH + filename;
        var audioStream = GD.Load<AudioStream>(fullPath);
        
        if (audioStream != null)
        {
            _musicPlayer.Stream = audioStream;
            _musicPlayer.Seek(0);
            _musicPlayer.Play();
            
            GD.Print($"Now playing: {filename}");
        }
        else
        {
            GD.PrintErr($"Failed to load music file: {fullPath}");
        }
    }

    // Play a sound effect
    public static void PlaySfx(string filename)
    {
        string fullPath = SFX_PATH + filename;
        var audioStream = GD.Load<AudioStream>(fullPath);
        
        if (audioStream != null)
        {
            _sfxPlayer.Stream = audioStream;
            _sfxPlayer.Play();
            //GD.Print($"Playing SFX: {filename}");
        }
        else
        {
            GD.PrintErr($"Failed to load SFX file: {fullPath}");
        }
    }

    // Stop the music
    public static void StopMusic()
    {
        _musicPlayer.Stop();
    }

    // Change music volume (in decibels)
    public static void SetMusicVolume(float volumeDb)
    {
        if (_musicPlayer != null) _musicPlayer.VolumeDb = volumeDb;
    }

    // Change SFX volume (in decibels)
    public static void SetSfxVolume(float volumeDb)
    {
        if (_sfxPlayer != null) _sfxPlayer.VolumeDb = volumeDb;
    }

    // Generate and play a simple tone
    public static void PlayGeneratedTone(float frequency = 440.0f, float duration = 1.0f, float amplitude = 0.5f)
    {
        // Create a new AudioStreamGenerator
        var generator = new AudioStreamGenerator();
        generator.MixRate = 44100; // CD quality
        generator.BufferLength = 0.5f; // Buffer length in seconds
        
        _generatedAudioPlayer.Stream = generator;
        _generatedAudioPlayer.Play();
        
        // Get the AudioStreamGeneratorPlayback from the player
        var playback = _generatedAudioPlayer.GetStreamPlayback() as AudioStreamGeneratorPlayback;
        
        if (playback != null)
        {
            // Number of samples to generate
            int sampleCount = (int)(duration * generator.MixRate);
            
            // Fill the buffer with a sine wave
            for (int i = 0; i < sampleCount; i++)
            {
                float phase = (float)i / generator.MixRate * frequency * Mathf.Tau;
                float sample = amplitude * Mathf.Sin(phase);
                
                // Push sample to buffer (left and right channels)
                playback.PushFrame(new Vector2(sample, sample));
            }
            
            GD.Print($"Generated tone at {frequency}Hz for {duration} seconds");
        }
    }

    // Generate white noise
    public static void PlayWhiteNoise(float duration = 1.0f, float amplitude = 0.2f)
    {
        var generator = new AudioStreamGenerator();
        generator.MixRate = 44100;
        generator.BufferLength = 0.5f;
        
        _generatedAudioPlayer.Stream = generator;
        _generatedAudioPlayer.Play();
        
        var playback = _generatedAudioPlayer.GetStreamPlayback() as AudioStreamGeneratorPlayback;
        
        if (playback != null)
        {
            // Create a random number generator
            var random = new Random();
            int sampleCount = (int)(duration * generator.MixRate);
            
            // Fill the buffer with white noise
            for (int i = 0; i < sampleCount; i++)
            {
                // Generate random value between -1 and 1
                float sample = (float)((random.NextDouble() * 2.0) - 1.0) * amplitude;
                
                // Push sample to buffer
                playback.PushFrame(new Vector2(sample, sample));
            }
            
            GD.Print($"Generated white noise for {duration} seconds");
        }
    }
}
