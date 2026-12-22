using System;
using System.Collections.Generic;
using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Text;
using Android.Views;
using Android.Views.Animations;
using Android.Widget;
using Wave.Code.LiquidGlassCode;
using Wave.GeneralStructedClasses;

namespace Wave.Code.ArtistCode
{
    /// <summary>
    /// Адаптер списка папок скачивания в окне фильтрации:
    /// - отображает имя папки скачивания и общее число треков;
    /// - справа от счётчика размещает анимированную векторную стрелку (не смайлик);
    /// - по нажатию на стрелку плавно раскрывает список отдельных артистов (разбитые коллаборации)
    ///   с количеством треков каждого артиста справа.
    /// </summary>
    internal sealed class ArtistListAdapter : BaseAdapter<ArtistEntry>
    {
        private readonly Context _context;
        private readonly IList<ArtistEntry> _items;
        private readonly float _density;
        private readonly LiquidBackdropController? _glassController;

        private readonly Drawable.ConstantState _darkGlassNormal;
        private readonly Drawable.ConstantState _darkGlassSelected;
        private readonly Drawable.ConstantState _lightGlassNormal;
        private readonly Drawable.ConstantState _lightGlassSelected;

        private readonly Drawable.ConstantState _darkSolidNormal;
        private readonly Drawable.ConstantState _darkSolidSelected;
        private readonly Drawable.ConstantState _lightSolidNormal;
        private readonly Drawable.ConstantState _lightSolidSelected;

        private string _selectedFolder = "";
        private string _selectedSubArtist = "";
        private bool _isLight;
        private bool _isGlassEnabled = true;

        /// <summary>Вызывается при выборе всей папки скачивания (или пункта «Все папки»).</summary>
        public event Action<ArtistEntry>? FolderSelected;
        /// <summary>Вызывается при выборе конкретного артиста внутри раскрытой папки.</summary>
        public event Action<ArtistEntry, FolderArtistItem>? SubArtistSelected;

        public ArtistListAdapter(
            Context context,
            IList<ArtistEntry> items,
            float density,
            LiquidBackdropController? glassController = null)
        {
            _context = context;
            _items = items;
            _density = density;
            _glassController = glassController;

            _darkGlassNormal = BuildCardDrawable(false, false, true).GetConstantState()!;
            _darkGlassSelected = BuildCardDrawable(false, true, true).GetConstantState()!;
            _lightGlassNormal = BuildCardDrawable(true, false, true).GetConstantState()!;
            _lightGlassSelected = BuildCardDrawable(true, true, true).GetConstantState()!;

            _darkSolidNormal = BuildCardDrawable(false, false, false).GetConstantState()!;
            _darkSolidSelected = BuildCardDrawable(false, true, false).GetConstantState()!;
            _lightSolidNormal = BuildCardDrawable(true, false, false).GetConstantState()!;
            _lightSolidSelected = BuildCardDrawable(true, true, false).GetConstantState()!;
        }

        private GradientDrawable BuildCardDrawable(bool isLight, bool isSelected, bool isGlass)
        {
            int[] colors;
            Color stroke;

            if (isGlass)
            {
                colors = isLight
                    ? (isSelected
                        ? new[] { Color.Argb(135, 255, 255, 255).ToArgb(), Color.Argb(95, 214, 232, 255).ToArgb() }
                        : new[] { Color.Argb(74, 255, 255, 255).ToArgb(), Color.Argb(40, 240, 246, 255).ToArgb() })
                    : (isSelected
                        ? new[] { Color.Argb(68, 255, 255, 255).ToArgb(), Color.Argb(34, 200, 220, 255).ToArgb() }
                        : new[] { Color.Argb(24, 255, 255, 255).ToArgb(), Color.Argb(10, 255, 255, 255).ToArgb() });

                stroke = isLight
                    ? (isSelected ? Color.Argb(150, 70, 96, 160) : Color.Argb(145, 255, 255, 255))
                    : (isSelected ? Color.Argb(135, 255, 255, 255) : Color.Argb(42, 255, 255, 255));
            }
            else
            {
                colors = isLight
                    ? (isSelected
                        ? new[] { Color.Rgb(230, 239, 255).ToArgb(), Color.Rgb(216, 228, 250).ToArgb() }
                        : new[] { Color.Rgb(255, 255, 255).ToArgb(), Color.Rgb(245, 248, 253).ToArgb() })
                    : (isSelected
                        ? new[] { Color.Rgb(44, 52, 76).ToArgb(), Color.Rgb(34, 40, 60).ToArgb() }
                        : new[] { Color.Rgb(26, 30, 44).ToArgb(), Color.Rgb(20, 24, 36).ToArgb() });

                stroke = isLight
                    ? (isSelected ? Color.Rgb(120, 150, 215) : Color.Rgb(218, 226, 240))
                    : (isSelected ? Color.Rgb(96, 116, 164) : Color.Rgb(42, 48, 68));
            }

            var card = new GradientDrawable(GradientDrawable.Orientation.TopBottom, colors);
            card.SetCornerRadius(14f * _density);
            card.SetStroke((int)Math.Max(1, _density), stroke);
            return card;
        }

        public void SetLightTheme(bool isLight)
        {
            if (_isLight == isLight) return;
            _isLight = isLight;
            NotifyDataSetChanged();
        }

        public void SetGlassEnabled(bool enabled)
        {
            if (_isGlassEnabled == enabled) return;
            _isGlassEnabled = enabled;
            NotifyDataSetChanged();
        }

        public void SetSelection(string folder, string subArtist = "")
        {
            if (string.Equals(_selectedFolder, folder, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(_selectedSubArtist, subArtist, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
            _selectedFolder = folder;
            _selectedSubArtist = subArtist;
            NotifyDataSetChanged();
        }

        public override ArtistEntry this[int position] => _items[position];
        public override int Count => _items.Count;
        public override long GetItemId(int position) => position;

        public override View GetView(int position, View? convertView, ViewGroup? parent)
        {
            LinearLayout card;
            ArtistViewHolder holder;

            if (convertView is LinearLayout existing && existing.Tag is ArtistViewHolder vh)
            {
                card = existing;
                holder = vh;
            }
            else
            {
                // Внешний вертикальный контейнер: верхняя строка папки + раскрывающийся список артистов
                card = new LinearLayout(_context)
                {
                    Orientation = Orientation.Vertical
                };

                var headerRow = new LinearLayout(_context)
                {
                    Orientation = Orientation.Horizontal
                };
                headerRow.SetGravity(GravityFlags.CenterVertical);
                int padH = (int)(13 * _density);
                int padV = (int)(10 * _density);
                headerRow.SetPadding(padH, padV, (int)(6 * _density), padV);

                var txtName = new TextView(_context)
                {
                    TextSize = 14f,
                    LayoutParameters = new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f)
                };
                txtName.SetSingleLine(true);
                txtName.Ellipsize = TextUtils.TruncateAt.End;

                var txtCount = new TextView(_context) { TextSize = 12f };
                txtCount.SetPadding((int)(8 * _density), 0, (int)(4 * _density), 0);

                // Контейнер нажатия для анимированной векторной стрелки
                var arrowZone = new FrameLayout(_context)
                {
                    LayoutParameters = new LinearLayout.LayoutParams((int)(34 * _density), (int)(32 * _density))
                };
                var arrow = new AnimatedChevronView(_context, _density)
                {
                    LayoutParameters = new FrameLayout.LayoutParams(
                        ViewGroup.LayoutParams.MatchParent,
                        ViewGroup.LayoutParams.MatchParent)
                };
                arrowZone.AddView(arrow);

                headerRow.AddView(txtName);
                headerRow.AddView(txtCount);
                headerRow.AddView(arrowZone);

                // Контейнер выпадающего списка исполнителей внутри папки
                var subList = new LinearLayout(_context)
                {
                    Orientation = Orientation.Vertical,
                    Visibility = ViewStates.Gone
                };
                subList.SetPadding((int)(14 * _density), 0, (int)(13 * _density), (int)(8 * _density));

                card.AddView(headerRow);
                card.AddView(subList);

                holder = new ArtistViewHolder(headerRow, txtName, txtCount, arrowZone, arrow, subList);
                if (_glassController != null)
                {
                    var folderGlass = new LiquidTrackGlassDrawable(card, _glassController, _density, 14f);
                    card.Background = folderGlass;
                    holder.Glass = folderGlass;
                }
                card.Tag = holder;
            }

            var item = _items[position];
            bool isSelected = item.IsAllItem
                ? string.IsNullOrEmpty(_selectedFolder)
                : (string.Equals(item.FolderName, _selectedFolder, StringComparison.OrdinalIgnoreCase) &&
                   string.IsNullOrEmpty(_selectedSubArtist));

            holder.Name.Text = item.IsAllItem ? "Все папки" : item.Name;
            holder.Count.Text = item.Count.ToString();

            bool hasExpandableArtists = !item.IsAllItem && item.Artists.Count > 0;
            holder.ArrowZone.Visibility = hasExpandableArtists ? ViewStates.Visible : ViewStates.Invisible;
            holder.Arrow.SetExpanded(item.IsExpanded, animate: false);

            // Перепривязываем обработчики клика на актуальный элемент списка
            holder.HeaderRow.Click -= null;
            holder.ArrowZone.Click -= null;

            holder.HeaderRow.SetOnClickListener(new ActionClickListener(() =>
            {
                FolderSelected?.Invoke(item);
            }));

            holder.ArrowZone.SetOnClickListener(new ActionClickListener(() =>
            {
                if (!hasExpandableArtists) return;
                item.IsExpanded = !item.IsExpanded;
                holder.Arrow.SetExpanded(item.IsExpanded, animate: true);
                ToggleSubListAnimated(holder.SubList, item, show: item.IsExpanded);
                _glassController?.InvalidateGlass();
            }));

            // Обновляем вложенный список исполнителей внутри папки (разбитые коллаборации)
            PopulateSubArtists(holder.SubList, item);
            holder.SubList.Visibility = (hasExpandableArtists && item.IsExpanded) ? ViewStates.Visible : ViewStates.Gone;

            Color primaryText = _isLight
                ? (isSelected ? Color.Rgb(12, 16, 28) : Color.Rgb(34, 40, 56))
                : (isSelected ? Color.Rgb(255, 255, 255) : Color.Rgb(230, 234, 246));
            Color secondaryText = _isLight ? Color.Rgb(88, 96, 120) : Color.Rgb(176, 182, 206);

            holder.Name.SetTypeface(null, isSelected ? TypefaceStyle.Bold : TypefaceStyle.Normal);
            holder.Name.SetTextColor(primaryText);
            holder.Count.SetTextColor(secondaryText);
            holder.Arrow.SetColor(secondaryText);

            if (!holder.HasBound || holder.LastSelected != isSelected || holder.LastLight != _isLight || holder.LastGlass != _isGlassEnabled)
            {
                holder.HasBound = true;
                holder.LastSelected = isSelected;
                holder.LastLight = _isLight;
                holder.LastGlass = _isGlassEnabled;

                if (holder.Glass != null)
                {
                    holder.Glass.SetState(_isLight, isSelected, _isGlassEnabled);
                }
                else
                {
                    var state = _isLight
                        ? (_isGlassEnabled
                            ? (isSelected ? _lightGlassSelected : _lightGlassNormal)
                            : (isSelected ? _lightSolidSelected : _lightSolidNormal))
                        : (_isGlassEnabled
                            ? (isSelected ? _darkGlassSelected : _darkGlassNormal)
                            : (isSelected ? _darkSolidSelected : _darkSolidNormal));
                    card.Background = state.NewDrawable(_context.Resources);
                }
            }

            holder.LastFolderKey = item.FolderName;
            holder.LastExpanded = item.IsExpanded;
            return card;
        }

        /// <summary>Заполняет выпадающий блок именами отдельных артистов внутри папки и их счётчиками.</summary>
        private void PopulateSubArtists(LinearLayout container, ArtistEntry folder)
        {
            container.RemoveAllViews();
            if (folder.IsAllItem || folder.Artists.Count == 0) return;

            var divider = new View(_context)
            {
                LayoutParameters = new LinearLayout.LayoutParams(
                    ViewGroup.LayoutParams.MatchParent,
                    Math.Max(1, (int)(0.75f * _density)))
            };
            divider.SetBackgroundColor(_isLight ? Color.Argb(34, 24, 34, 58) : Color.Argb(30, 255, 255, 255));
            container.AddView(divider);

            for (int i = 0; i < folder.Artists.Count; i++)
            {
                var artistItem = folder.Artists[i];
                bool artistSelected =
                    string.Equals(_selectedFolder, folder.FolderName, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(_selectedSubArtist, artistItem.Name, StringComparison.OrdinalIgnoreCase);

                var subRow = new LinearLayout(_context)
                {
                    Orientation = Orientation.Horizontal,
                    LayoutParameters = new LinearLayout.LayoutParams(
                        ViewGroup.LayoutParams.MatchParent,
                        ViewGroup.LayoutParams.WrapContent)
                };
                subRow.SetGravity(GravityFlags.CenterVertical);
                subRow.SetPadding((int)(10 * _density), (int)(7 * _density), (int)(8 * _density), (int)(7 * _density));

                if (artistSelected)
                {
                    var pill = new GradientDrawable();
                    pill.SetCornerRadius(10f * _density);
                    pill.SetColor(_isLight ? Color.Argb(55, 56, 98, 210) : Color.Argb(44, 136, 174, 255));
                    subRow.Background = pill;
                }

                var nameView = new TextView(_context)
                {
                    Text = artistItem.Name,
                    TextSize = 13f,
                    LayoutParameters = new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f)
                };
                nameView.SetSingleLine(true);
                nameView.Ellipsize = TextUtils.TruncateAt.End;
                nameView.SetTypeface(null, artistSelected ? TypefaceStyle.Bold : TypefaceStyle.Normal);
                nameView.SetTextColor(_isLight
                    ? (artistSelected ? Color.Rgb(24, 42, 92) : Color.Rgb(58, 66, 90))
                    : (artistSelected ? Color.Rgb(255, 255, 255) : Color.Rgb(204, 212, 234)));

                var countView = new TextView(_context)
                {
                    Text = artistItem.Count.ToString(),
                    TextSize = 11.5f
                };
                countView.SetTextColor(_isLight ? Color.Rgb(104, 114, 140) : Color.Rgb(152, 162, 190));

                subRow.AddView(nameView);
                subRow.AddView(countView);

                var capturedArtist = artistItem;
                subRow.SetOnClickListener(new ActionClickListener(() =>
                {
                    SubArtistSelected?.Invoke(folder, capturedArtist);
                }));

                container.AddView(subRow);
            }
        }

        /// <summary>Плавно показывает или скрывает выпадающий список артистов внутри карточки папки.</summary>
        private void ToggleSubListAnimated(LinearLayout subList, ArtistEntry folder, bool show)
        {
            subList.Animate()?.Cancel();
            if (show)
            {
                PopulateSubArtists(subList, folder);
                subList.Alpha = 0f;
                subList.TranslationY = -8f * _density;
                subList.Visibility = ViewStates.Visible;
                subList.Animate()?
                    .Alpha(1f)
                    .TranslationY(0f)
                    .SetDuration(230)
                    .SetInterpolator(new DecelerateInterpolator(1.6f))
                    .Start();
            }
            else
            {
                subList.Animate()?
                    .Alpha(0f)
                    .TranslationY(-6f * _density)
                    .SetDuration(170)
                    .SetInterpolator(new AccelerateInterpolator(1.3f))
                    .WithEndAction(new Java.Lang.Runnable(() =>
                    {
                        subList.Visibility = ViewStates.Gone;
                        subList.Alpha = 1f;
                        subList.TranslationY = 0f;
                        _glassController?.InvalidateGlass();
                    }))
                    .Start();
            }
        }

        private sealed class ActionClickListener : Java.Lang.Object, View.IOnClickListener
        {
            private readonly Action _action;
            public ActionClickListener(Action action) => _action = action;
            public void OnClick(View? v) => _action();
        }
    }
}
