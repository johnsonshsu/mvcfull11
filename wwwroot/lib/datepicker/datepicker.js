$(function () {
    // 設定中文語系
    $.datepicker.setDefaults($.datepicker.regional["zh-TW"]);
    $.timepicker.setDefaults($.timepicker.regional["zh-TW"]);

    // 初始化日期選擇器
    $(".datepicker").datepicker({
        //設定允許通過下拉框列表選取月份。
        changeMonth: true,
        //設定允許通過下拉框列表選取年份。
        changeYear: true,
        //是否在面板的頭部年份後面顯示月份
        showMonthAfterYear: true,
        //是否在當前面板顯示上、下兩個月的一些日期數
        showOtherMonths: true,
        //設定是否在面板上顯示相關的按鈕
        showButtonPanel: true,
        //如果設定為true，則約束當前輸入的日期格式。
        constrainInput: true,
        //設定什麼事件觸發顯示日期外掛的面板，可選值：focus, button, both
        showOn: 'focus',
        //設定日期格式
        dateFormat: 'yy/mm/dd',
        showAnim: '',
        beforeShow: function (input, inst) {
            inst._origVal = $(input).val();
            inst._userSelected = false;
            inst.dpDiv[0].style.clip = '';
            var $this = $(this);
            var top = $this.offset().top + $this.outerHeight();
            var left = $this.offset().left;
            // setTimeout(0) 讓位置覆寫在 jQuery UI 自身定位之後執行
            setTimeout(function () {
                inst.dpDiv[0].style.clip = '';
                inst.dpDiv.css({ top: top, left: left });
            }, 0);
        },
        // 使用者點選日期時標記為已選擇
        onSelect: function (dateText, inst) {
            inst._userSelected = true;
        },
        // 未選擇就關閉時，還原原始值
        onClose: function (dateText, inst) {
            if (!inst._userSelected && dateText === '') {
                $(this).val(inst._origVal !== undefined ? inst._origVal : '');
            }
            inst._userSelected = false;
        }
    });

    // 初始化年度選擇器
    $(".yearpicker").datepicker({
        dateFormat: 'yy',
        changeYear: true,
        showButtonPanel: true,
        closeText: '確定',

        beforeShow: function (input, inst) {
            inst._confirmed = false;
            inst._origVal = $(input).val();
            inst.dpDiv[0].style.clip = '';
            setTimeout(function () {
                inst.dpDiv[0].style.clip = '';
                inst.dpDiv.find('.ui-datepicker-calendar').hide();
                inst.dpDiv.find('.ui-datepicker-month').hide();
                // 用 mousedown（早於 click）偵測使用者主動按下確定
                inst.dpDiv.find('.ui-datepicker-close')
                    .off('mousedown.yearpicker')
                    .on('mousedown.yearpicker', function () {
                        inst._confirmed = true;
                    });
            }, 0);
        },

        onClose: function (dateText, inst) {
            if (inst._confirmed) {
                var year = inst.dpDiv.find('.ui-datepicker-year :selected').val();
                if (year) $(this).val(year);
            } else {
                // 未按確定就關閉（點外部 / ESC），還原原始值
                $(this).val(inst._origVal !== undefined ? inst._origVal : '');
            }
            // 還原面板狀態，避免污染後續開啟的其他 picker
            inst.dpDiv.find('.ui-datepicker-calendar').show();
            inst.dpDiv.find('.ui-datepicker-month').show();
            inst.dpDiv.find('.ui-datepicker-close').off('mousedown.yearpicker');
        },

        onChangeMonthYear: function (year, month, inst) {
            setTimeout(function () {
                inst.dpDiv.find('.ui-datepicker-calendar').hide();
                inst.dpDiv.find('.ui-datepicker-month').hide();
            }, 0);
        }
    });

    // 初始化年月選擇器
    $(".monthpicker").datepicker({
        dateFormat: 'yy/mm',
        changeMonth: true,
        changeYear: true,
        showButtonPanel: true,

        beforeShow: function (input, inst) {
            inst._confirmed = false;
            inst._origVal = $(input).val();
            inst.dpDiv[0].style.clip = '';
            setTimeout(function () {
                inst.dpDiv[0].style.clip = '';
                inst.dpDiv.find('.ui-datepicker-calendar').hide();
                // 用 mousedown（早於 click）偵測使用者主動按下確定
                inst.dpDiv.find('.ui-datepicker-close')
                    .off('mousedown.monthpicker')
                    .on('mousedown.monthpicker', function () {
                        inst._confirmed = true;
                    });
            }, 0);
        },

        onClose: function (dateText, inst) {
            if (inst._confirmed) {
                var month = inst.selectedMonth + 1;
                var year = inst.selectedYear;
                if (month < 10) month = '0' + month;
                $(this).val(year + '/' + month);
            } else {
                // 未按確定就關閉（點外部 / ESC），還原原始值
                $(this).val(inst._origVal !== undefined ? inst._origVal : '');
            }
            // 還原面板狀態，避免污染後續開啟的其他 picker
            inst.dpDiv.find('.ui-datepicker-calendar').show();
            inst.dpDiv.find('.ui-datepicker-close').off('mousedown.monthpicker');
        },

        onChangeMonthYear: function (year, month, inst) {
            setTimeout(function () {
                inst.dpDiv.find('.ui-datepicker-calendar').hide();
            }, 0);
        }
    });

    // 初始化年月日時間選擇器
    $(".datetimepicker").datetimepicker({
        dateFormat: 'yy/mm/dd',
        timeFormat: 'HH:mm',
        controlType: 'select',   // 時間用下拉選單
        oneLine: true            // 日期時間在同一行顯示
    });

    // ── 核心修正：覆寫 dpDiv 的 show/hide 為立即版本 ──────────────────────────
    // jQuery UI 的 _showDatepicker 呼叫 dpDiv.show(null)，
    //            _hideDatepicker 呼叫 dpDiv.hide(null, postProcess)，
    // null 作為 duration 在 jQuery.speed() 中 fallback 為預設值 400ms，
    // 導致切換欄位時 hide(400ms) 與 show(400ms) 非同步重疊，面板顯示為細白邊。
    // 覆寫後 hide/show 均為同步立即執行，完全消除動畫衝突。
    // 注意：_hideDatepicker 在 !showAnim 時已同步呼叫 postProcess()，
    //       因此覆寫後忽略 callback 參數不影響功能正確性。
    $.datepicker.dpDiv.show = function () {
        // 清除 fold 動畫殘留的 clip inline style：
        // 若切換 picker 時 fold 被中斷，clip 會停在中間值（如 rect(0,250,15,0)）並永久保留，
        // 導致每次顯示都只出現 15px 細帶，與 display/height 無關。
        this[0].style.clip = '';
        return $.fn.show.call(this);
    };
    $.datepicker.dpDiv.hide = function () {
        return $.fn.hide.call(this);
    };
    //鍵盤操作：
    //page up/down - 上一月、下一月
    //ctrl page up/down - 上一年、下一年
    //ctrl home - 當前月或最後一次開啟的日期
    //ctrl left/right - 上一天、下一天
    //ctrl up/down - 上一週、下一週
    //enter - 確定選擇日期
    //ctrl end - 關閉並清除已選擇的日期
    //escape - 關閉並取消選擇
    //----------------------------------------------
    //日期格式：
    //d - 每月的第幾天 (沒有前導零)
    //dd - 每月的第幾天(兩位數字)
    //o - 一年中的第幾天(沒有前導零)
    //oo - 一年中的第幾天(三位數字)
    //D - day name short
    //DD - day name long
    //m - 月份(沒有前導零)
    //mm - 月份(兩位數字)
    //M - month name short
    //MM - month name long
    //y - 年份(兩位數字)
    //yy - 年份(四位數字)

    //datetimepicker 參數說明：
    //| 參數 | 說明 |
    //| -------------------- | -------------------------- |
    //| `dateFormat` | 日期格式，例如`yy-mm-dd` |
    //| `timeFormat` | 時間格式，例如 `HH:mm`、`hh:mm tt` |
    //| `controlType` | `slider` 或 `select`（下拉選單）  |
    //| `stepMinute` | 分鐘的步進值（預設 1）               |
    //| `hourMin`, `hourMax` | 限制小時範圍 |
    //| `minDate`, `maxDate` | 限制可選日期範圍 |

});
