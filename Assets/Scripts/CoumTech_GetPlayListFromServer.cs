using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using System;
using Defective.JSON;
using System.Collections.Generic;
using static System.Net.WebRequestMethods;
using TMPro;
using Unity.VisualScripting;
using TMPro.EditorUtilities;
using UnityEngine.UI;

public class SongData
{
    public string id;
    public string title;
    public string artist;
    public string url;
    public string cover;
    public string duration;
    public string genre;
    public string shareLink;
    public string source;
}

public class PlayList
{
    public List<SongData> songs;
}

public class ServicesData
{
    public bool soundcloud;
    public bool qobuz;
}

public class PlayListData
{
    public PlayList data;
    public string source;
    public ServicesData services;
}


public class CoumTech_GetPlayListFromServer : MonoBehaviour
{
    string playListData_String = "";
    JSONObject playListData_JSON;

    PlayList playList;
    int playListIndex = -1;


    const string SERVER = "https://unity-api-995481128326.us-central1.run.app";
    const string GET_PLAYLIST_URL = "/api/sdk/songs";

    AudioSource audioSource;

    public int numberOfSongsPerAd = 3;
    public AudioClip[] adClips;

    int songToAdIndex;

    void Start()
    {
        GameObject goAudioSource = new GameObject("CoumTech:AudioSource");
        audioSource = goAudioSource.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;

        GetPlaylistFromServerAsJSON();
    }

    void GetPlaylistFromServerAsJSON()
    {
        
        StartCoroutine(co_GetPlaylistFromServer(SERVER + GET_PLAYLIST_URL, HandlePlaybackData));
    }

    public void GoToNextSong()
    {
        audioSource.Stop();
    }

    IEnumerator co_GetPlaylistFromServer(string url, Action<string> callback = null)
    {
        var request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();
        var data = request.downloadHandler.text;

        if(callback != null)
        {
            callback(data);
        }
    }

    private void HandlePlaybackData(string data)
    {
        Debug.Log(data);
        playListData_String = data;

        playListData_JSON = new JSONObject(playListData_String);

        playList = new PlayList();
        playList.songs = new List<SongData>();
        playListIndex = -1;

        songToAdIndex = numberOfSongsPerAd;


        var val_data = playListData_JSON.GetField("data");
        for(int i = 0; i < val_data.list.Count; i++)
        {
            SongData songData = new SongData();

            songData.title = val_data.list[i].GetField("title").stringValue;
            songData.artist = val_data.list[i].GetField("artist").stringValue;
            songData.url = val_data.list[i].GetField("url").stringValue;
            songData.cover = val_data.list[i].GetField("cover").stringValue;

            if (songData.url != null)
            {
                playList.songs.Add(songData);
            }
        }

        /* // Access Additional JSON Info
        var val_source = playListData_JSON.GetField("source");
        var val_services = playListData_JSON.GetField("services");
        for (int i = 0; i < val_services.list.Count; i++)
        {
            Debug.Log(val_services.list[i].GetField("soundcloud"));
            Debug.Log(val_services.list[i].GetField("qobuz"));
        }*/

        StartPlayingPlayListAndAds();
    }

    void StartPlayingPlayListAndAds()
    {
        if(playList.songs.Count == 0)
        {
            Debug.Log("There are no songs on the play list");
        }

        StartCoroutine(TraversePlayList());
    }

    IEnumerator TraversePlayList()
    {
        Debug.Log("TraversePlayList");
        playListIndex += 1;
        while(true)
        {
            SongData songData = playList.songs[playListIndex];
            yield return StartCoroutine(DownloadAndPlaySong(songData.url));
            FillInSongDetails(songData);
            yield return new WaitWhile(() => audioSource.isPlaying);

            songToAdIndex--;

            if (songToAdIndex == 0)
            {
                songToAdIndex = numberOfSongsPerAd;
                yield return StartCoroutine(PlayRandomAd());
                yield return new WaitWhile(() => audioSource.isPlaying);
            }
            playListIndex += 1;
            if (playListIndex >= playList.songs.Count)
            {
                playListIndex = 0;
            }
        }
    }

    void FillInSongDetails(SongData songData)
    {
        GameObject gameObject = GameObject.Find("CoumTech:SongTitle");
        if(gameObject != null)
        {
            TextMeshProUGUI text = gameObject.GetComponentInChildren<TextMeshProUGUI>();
            if (songData.title != null)
            {
                Debug.Log("Fill in Song Title: " + songData.title);
                text.text = songData.title;
            }
            else
            {
                text.text = "Unknown";
            }
        }
        gameObject = GameObject.Find("CoumTech:SongArtist");
        if (gameObject != null)
        {
            TextMeshProUGUI text = gameObject.GetComponentInChildren<TextMeshProUGUI>();
            if (songData.artist != null)
            {
                Debug.Log("Fill in Song Artist: " + songData.artist);
                text.text = songData.artist;
            }
            else
            {
                text.text = "Unknown";
            }
        }
        gameObject = GameObject.Find("CoumTech:SongAlbumCover");
        if (gameObject != null)
        {
            RawImage image = gameObject.GetComponentInChildren<RawImage>();
            if (songData.cover != null)
            {
                Debug.Log("Fill in Song Album Cover Image: " + songData.cover);
                StartCoroutine(SetImageFromURL(image, songData.cover));
            }
            else
            {
                image.texture = null;
            }
        }
    }

    IEnumerator SetImageFromURL(RawImage image, string MediaUrl)
    {
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(MediaUrl);
        yield return request.SendWebRequest();
        if (request.isNetworkError || request.isHttpError)
            Debug.Log(request.error);
        else
            image.texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
    }

    IEnumerator PlayRandomAd()
    {
        Debug.Log("PlayRandomAd");

        if(adClips.Length == 0)
        {
            Debug.Log("No ads found");
            yield return false;
        }

        int randomAdIndex = UnityEngine.Random.Range(0, adClips.Length);

        audioSource.clip = adClips[randomAdIndex];
        audioSource.Play();

        yield return false;
    }

    IEnumerator DownloadAndPlaySong(string url)
    {
        // url = "https://cf-preview-media.sndcdn.com/preview/0/30/0zAF6tFWiWmA.128.mp3?Policy=eyJTdGF0ZW1lbnQiOlt7IlJlc291cmNlIjoiKjovL2NmLXByZXZpZXctbWVkaWEuc25kY2RuLmNvbS9wcmV2aWV3LzAvMzAvMHpBRjZ0RldpV21BLjEyOC5tcDMqIiwiQ29uZGl0aW9uIjp7IkRhdGVMZXNzVGhhbiI6eyJBV1M6RXBvY2hUaW1lIjoxNzU3NTkxMzIyfX19XX0_&Signature=eOH0~r9AMZ8MuyLoGPiPVzl4t46PyoFmpvv4nsxWoFQj6zfQ9lRrCGQgXP1bzZk0IDxSPQ-6XU505dbLf5wtUTTMfVcn-d7XAxxJl0izSlL2oGx5CyaNCDKnQraA1MKYmITJWBL-HF9h8ix1ym6na-O0vQHWJNsKR3z58rBoUz0l8gyx1mQ0E1yWPCgVIf6iD~Jh~1juOdeDmZqB6rpn~eInmoYwZpnhxnDpxIV~GR2tin4h39yghuEyk-aay4T8k5HuOcQt436Jw-9Shi9Naaqqnn4mH3Jt9tGLjWE9Y3lSWtFa0gtdWsOC5Ez2VH~M8xOjXtXT5uAowAqehxLY2A__&Key-Pair-Id=APKAI6TU7MMXM5DG6EPQ";
        Debug.Log("DownloadSong " + url);
        WWW www = new WWW(url); // .ToSafeString()
        yield return www;

        if(www.error != null)
        {
            Debug.Log("Unable to access song url: " + url);
            yield return false;
        }
        else
        {
            Debug.Log("Playing " + url);
            audioSource.clip = www.GetAudioClip(false, true, AudioType.MPEG);
            audioSource.Play();
            yield return true;
        }

    }
}
