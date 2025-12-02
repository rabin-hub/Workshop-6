using System;
using System.Collections.Generic;
using System.Linq;

public class Music
{
    public string Title { get; set; }
    public int DurationInSeconds { get; set; }
}

public class MusicService
{
    public Music FirstSong(List<Music> songs) => songs.First();

    public Music LastSong(List<Music> songs) => songs.Last();

    public Music FirstAboveSeconds(List<Music> songs, int seconds) => songs.First(s => s.DurationInSeconds > seconds);

    public Music FirstOrDefaultAboveSeconds(List<Music> songs, int seconds) => songs.FirstOrDefault(s => s.DurationInSeconds > seconds);
}
