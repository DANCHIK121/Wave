using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Wave.GeneralStructedClasses
{
    /// <summary>
    /// Модель трека, полученного от API-сервера стриминга Wave.
    /// </summary>
    public sealed class StreamTrack
    {
        public string Id { get; set; } = "";
        public string TrackKey { get; set; } = "";
        public string Title { get; set; } = "";
        public string Artist { get; set; } = "";
        public string Duration { get; set; } = "";
        public string Folder { get; set; } = "";
        public string Filename { get; set; } = "";
        public string RelativePath { get; set; } = "";
        public long SizeBytes { get; set; }
        public long ModifiedAt { get; set; }
        public string StreamUrl { get; set; } = "";
        public string CoverUrl { get; set; } = "";
        public int LikeCount { get; set; }
        public bool IsLiked { get; set; }
        public double? LoudnessLufs { get; set; }
        public double? GainDb { get; set; }
        public double? PeakLinear { get; set; }
    }

    /// <summary>
    /// Отдельный исполнитель внутри папки скачивания (результат разбиения коллабораций)
    /// с количеством его треков в данной папке.
    /// </summary>
    public sealed class FolderArtistItem
    {
        public string Name { get; set; } = "";
        public int Count { get; set; }
    }

    /// <summary>
    /// Элемент бокового окна фильтрации: представляет папку скачивания
    /// и вложенный список всех исполнителей, встречающихся в ней.
    /// </summary>
    public sealed class ArtistEntry
    {
        /// <summary>Отображаемое имя папки скачивания (или «Все папки» для пункта сброса).</summary>
        public string Name { get; set; } = "";
        /// <summary>Исходное значение поля Folder на сервере.</summary>
        public string FolderName { get; set; } = "";
        /// <summary>Общее число треков в папке.</summary>
        public int Count { get; set; }
        /// <summary>Признак корневого элемента «Все папки».</summary>
        public bool IsAllItem { get; set; }
        /// <summary>Разбитый список исполнителей внутри папки (например, Anna Asti и Jony отдельно).</summary>
        public List<FolderArtistItem> Artists { get; set; } = new();
        /// <summary>Текущее состояние раскрытия анимированного выпадающего списка.</summary>
        public bool IsExpanded { get; set; }
    }

    /// <summary>
    /// Разбивает строку коллаборации (например, «Anna Asti и Jony», «A feat. B & C»)
    /// на отдельных исполнителей без дубликатов внутри одного трека.
    /// </summary>
    public static class ArtistCollaborationSplitter
    {
        private static readonly Regex CollaborationSplitRegex = new(
            @"(?:\s+(?:feat\.?|ft\.?|featuring|vs\.?|with|and|и|x|х)\s+|\s*[,;&/]+\s*)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public static List<string> SplitArtists(string? rawArtist)
        {
            var result = new List<string>();
            if (string.IsNullOrWhiteSpace(rawArtist))
            {
                result.Add("Неизвестный исполнитель");
                return result;
            }

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string[] parts = CollaborationSplitRegex.Split(rawArtist.Trim());
            foreach (string raw in parts)
            {
                string cleaned = raw.Trim().Trim('"', '\'', '(', ')', '.');
                if (cleaned.Length == 0) continue;
                if (seen.Add(cleaned))
                {
                    result.Add(cleaned);
                }
            }

            if (result.Count == 0)
            {
                result.Add(rawArtist.Trim());
            }
            return result;
        }
    }

    /// <summary>
    /// Пресет 5-полосного эквалайзера.
    /// </summary>
    public sealed class EqualizerPreset
    {
        public string Id { get; }
        public string Name { get; }
        public float[] BandGainsDb { get; }

        public EqualizerPreset(string id, string name, float[] bandGainsDb)
        {
            Id = id;
            Name = name;
            BandGainsDb = bandGainsDb;
        }
    }

    /// <summary>
    /// Настройки эквалайзера, сохраняемые в SharedPreferences.
    /// </summary>
    public sealed class EqualizerSettings
    {
        public const int BandCount = 5;
        public static readonly float[] BandFrequenciesHz = { 60f, 230f, 910f, 3600f, 14000f };
        public static readonly string[] BandLabels = { "60 Гц", "230 Гц", "910 Гц", "3.6 кГц", "14 кГц" };

        public static readonly EqualizerPreset[] Presets =
        {
            new("flat", "Ровный", new[] { 0f, 0f, 0f, 0f, 0f }),
            new("bass", "Бас", new[] { 6.0f, 4.5f, 0.5f, -0.5f, 0.5f }),
            new("vocal", "Вокал", new[] { -2.0f, 0.5f, 4.5f, 3.0f, 0.5f }),
            new("rock", "Рок", new[] { 4.5f, 2.5f, -1.0f, 3.0f, 4.5f }),
            new("custom", "Свой", new[] { 0f, 0f, 0f, 0f, 0f })
        };

        public bool Enabled { get; set; }
        public string PresetId { get; set; } = "flat";
        public float[] BandGainsDb { get; set; } = new float[BandCount];

        public EqualizerSettings Clone()
        {
            var copy = new float[BandCount];
            for (int i = 0; i < BandCount; i++)
            {
                copy[i] = i < BandGainsDb.Length ? BandGainsDb[i] : 0f;
            }
            return new EqualizerSettings
            {
                Enabled = Enabled,
                PresetId = PresetId,
                BandGainsDb = copy
            };
        }

        public static EqualizerPreset FindPreset(string? id)
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                foreach (var preset in Presets)
                {
                    if (preset.Id == id) return preset;
                }
            }
            return Presets[0];
        }
    }

    // =========================================================================
    // DTO единой системы аккаунтов
    // =========================================================================

    /// <summary>Публичные данные аккаунта без хэша пароля.</summary>
    public sealed class PublicAccount
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = "";

        [JsonPropertyName("username")]
        public string Username { get; set; } = "";

        [JsonPropertyName("createdAt")]
        public long CreatedAt { get; set; }
    }

    /// <summary>Тело запроса регистрации и входа.</summary>
    public sealed class AuthRequest
    {
        [JsonPropertyName("username")]
        public string Username { get; set; } = "";

        [JsonPropertyName("password")]
        public string Password { get; set; } = "";
    }

    /// <summary>Ответ сервера при успешной регистрации или входе.</summary>
    public sealed class AuthResponse
    {
        [JsonPropertyName("token")]
        public string Token { get; set; } = "";

        [JsonPropertyName("expiresAt")]
        public long ExpiresAt { get; set; }

        [JsonPropertyName("account")]
        public PublicAccount? Account { get; set; }
    }

    /// <summary>Ответ проверки текущей сессии `/api/auth/me`.</summary>
    public sealed class AuthMeResponse
    {
        [JsonPropertyName("authenticated")]
        public bool Authenticated { get; set; }

        [JsonPropertyName("recommendationsEnabled")]
        public bool RecommendationsEnabled { get; set; }

        [JsonPropertyName("account")]
        public PublicAccount? Account { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }
    }

    public sealed class DownloadedCatalogResponse
    {
        [JsonPropertyName("outputDir")]
        public string OutputDir { get; set; } = "";

        [JsonPropertyName("totalTracks")]
        public int TotalTracks { get; set; }

        [JsonPropertyName("folders")]
        public List<string> Folders { get; set; } = new();

        [JsonPropertyName("tracks")]
        public List<DownloadedTrackDto> Tracks { get; set; } = new();

        [JsonPropertyName("encryptionRequired")]
        public bool EncryptionRequired { get; set; }

        [JsonPropertyName("cipher")]
        public string Cipher { get; set; } = "";

        [JsonPropertyName("recommendationsEnabled")]
        public bool RecommendationsEnabled { get; set; }

        [JsonPropertyName("account")]
        public PublicAccount? Account { get; set; }
    }

    public sealed class DownloadedTrackDto
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("trackKey")]
        public string? TrackKey { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("artist")]
        public string? Artist { get; set; }

        [JsonPropertyName("duration")]
        public string? Duration { get; set; }

        [JsonPropertyName("folder")]
        public string? Folder { get; set; }

        [JsonPropertyName("filename")]
        public string? Filename { get; set; }

        [JsonPropertyName("relativePath")]
        public string? RelativePath { get; set; }

        [JsonPropertyName("sizeBytes")]
        public long SizeBytes { get; set; }

        [JsonPropertyName("modifiedAt")]
        public long ModifiedAt { get; set; }

        [JsonPropertyName("streamUrl")]
        public string? StreamUrl { get; set; }

        [JsonPropertyName("coverUrl")]
        public string? CoverUrl { get; set; }

        [JsonPropertyName("likeCount")]
        public int LikeCount { get; set; }

        [JsonPropertyName("isLiked")]
        public bool IsLiked { get; set; }

        [JsonPropertyName("loudnessLufs")]
        public double? LoudnessLufs { get; set; }

        [JsonPropertyName("gainDb")]
        public double? GainDb { get; set; }

        [JsonPropertyName("peakLinear")]
        public double? PeakLinear { get; set; }

        public StreamTrack ToStreamTrack()
        {
            string key = !string.IsNullOrWhiteSpace(TrackKey)
                ? TrackKey!
                : (!string.IsNullOrWhiteSpace(Id)
                    ? Id!
                    : (RelativePath ?? Filename ?? ""));

            return new StreamTrack
            {
                Id = key,
                TrackKey = key,
                Title = Title ?? "",
                Artist = Artist ?? "",
                Duration = Duration ?? "",
                Folder = Folder ?? "",
                Filename = Filename ?? "",
                RelativePath = RelativePath ?? "",
                SizeBytes = SizeBytes,
                ModifiedAt = ModifiedAt,
                StreamUrl = StreamUrl ?? "",
                CoverUrl = CoverUrl ?? "",
                LikeCount = LikeCount,
                IsLiked = IsLiked,
                LoudnessLufs = LoudnessLufs,
                GainDb = GainDb,
                PeakLinear = PeakLinear
            };
        }
    }

    public sealed class NextTrackRequest
    {
        [JsonPropertyName("currentTrackId")]
        public string? CurrentTrackId { get; set; }

        [JsonPropertyName("shuffle")]
        public bool Shuffle { get; set; }

        [JsonPropertyName("repeatMode")]
        public string RepeatMode { get; set; } = "all";

        [JsonPropertyName("direction")]
        public string Direction { get; set; } = "next";

        [JsonPropertyName("artistFilter")]
        public string? ArtistFilter { get; set; }

        [JsonPropertyName("queryFilter")]
        public string? QueryFilter { get; set; }

        [JsonPropertyName("recentIds")]
        public List<string> RecentIds { get; set; } = new();

        [JsonPropertyName("deviceId")]
        public string DeviceId { get; set; } = "";

        /// <summary>Если false — запрос предзагрузки не сдвигает стек истории на сервере.</summary>
        [JsonPropertyName("commit")]
        public bool Commit { get; set; } = true;
    }

    /// <summary>Запрос явной фиксации трека в серверной истории воспроизведения.</summary>
    public sealed class PlaybackCommitRequest
    {
        [JsonPropertyName("trackId")]
        public string TrackId { get; set; } = "";

        [JsonPropertyName("deviceId")]
        public string DeviceId { get; set; } = "";
    }

    public sealed class NextTrackResponse
    {
        [JsonPropertyName("track")]
        public DownloadedTrackDto? Track { get; set; }

        [JsonPropertyName("preloadTrack")]
        public DownloadedTrackDto? PreloadTrack { get; set; }

        [JsonPropertyName("totalCandidates")]
        public int TotalCandidates { get; set; }

        [JsonPropertyName("recommendationScore")]
        public double? RecommendationScore { get; set; }

        [JsonPropertyName("recommendationsEnabled")]
        public bool RecommendationsEnabled { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }

        [JsonPropertyName("historyIndex")]
        public int? HistoryIndex { get; set; }

        [JsonPropertyName("historyLen")]
        public int HistoryLen { get; set; }
    }

    public sealed class LikeRequest
    {
        [JsonPropertyName("trackId")]
        public string TrackId { get; set; } = "";

        [JsonPropertyName("artist")]
        public string Artist { get; set; } = "";

        [JsonPropertyName("title")]
        public string Title { get; set; } = "";

        [JsonPropertyName("folder")]
        public string Folder { get; set; } = "";

        [JsonPropertyName("liked")]
        public bool Liked { get; set; }
    }

    public sealed class LikeResponse
    {
        [JsonPropertyName("ok")]
        public bool Ok { get; set; }

        [JsonPropertyName("trackId")]
        public string TrackId { get; set; } = "";

        [JsonPropertyName("liked")]
        public bool Liked { get; set; }

        [JsonPropertyName("likeCount")]
        public int LikeCount { get; set; }

        [JsonPropertyName("totalLikes")]
        public int TotalLikes { get; set; }
    }

    public sealed class CryptoHandshakeRequest
    {
        [JsonPropertyName("clientPublicKey")]
        public string ClientPublicKey { get; set; } = "";

        [JsonPropertyName("deviceId")]
        public string DeviceId { get; set; } = "";

        [JsonPropertyName("authToken")]
        public string? AuthToken { get; set; }
    }

    public sealed class CryptoHandshakeResponse
    {
        [JsonPropertyName("sessionId")]
        public string SessionId { get; set; } = "";

        [JsonPropertyName("serverPublicKey")]
        public string ServerPublicKey { get; set; } = "";

        [JsonPropertyName("salt")]
        public string Salt { get; set; } = "";

        [JsonPropertyName("cipher")]
        public string Cipher { get; set; } = "";

        [JsonPropertyName("expiresInSecs")]
        public long ExpiresInSecs { get; set; }
    }

    public sealed class DeviceHeartbeatRequest
    {
        [JsonPropertyName("deviceId")]
        public string DeviceId { get; set; } = "";
    }
}
