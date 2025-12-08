using HtmlAgilityPack;
using System.Globalization;
using System.Text.RegularExpressions;
using TVTTeam.Libraries.Models;

namespace TVTTeam.Libraries.Extensions
{
    public static class CsgtHtmlParser
    {
        // ====== PARSE 1 BLOCK (giữ nguyên như bạn đang có) ======
        public static TrafficViolationLookupResult ParseFormHorizontal(string html)
        {
            var result = new TrafficViolationLookupResult
            {
                RawHtml = html
            };

            if (string.IsNullOrWhiteSpace(html))
                return result;

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var container =
                doc.DocumentNode.SelectSingleNode("//div[contains(@class,'form-horizontal') and starts-with(@id,'bodyPrint')]")
                ?? doc.DocumentNode.SelectSingleNode("//div[contains(@class,'form-horizontal')]")
                ?? doc.DocumentNode;

            string? GetByLabel(string labelKey)
            {
                var labelNodes = container.SelectNodes(".//label") ?? new HtmlNodeCollection(null);

                foreach (var lb in labelNodes)
                {
                    var text = Clean(lb.InnerText);
                    if (ContainsKey(text, labelKey))
                    {
                        var row = lb.Ancestors("div")
                                    .FirstOrDefault(a => a.GetAttributeValue("class", "").Contains("row"));

                        if (row != null)
                        {
                            var valueDiv = row.SelectSingleNode(".//div[contains(@class,'col-md-9')]");
                            var valueText = Clean(valueDiv?.InnerText);
                            return string.IsNullOrWhiteSpace(valueText) ? null : valueText;
                        }

                        var parent = lb.ParentNode;
                        var siblingValue = parent?
                            .SelectSingleNode(".//following-sibling::div[contains(@class,'col-md-9')]");

                        var v2 = Clean(siblingValue?.InnerText);
                        return string.IsNullOrWhiteSpace(v2) ? null : v2;
                    }
                }

                return null;
            }

            result.PlateNumber = GetByLabel("Biển kiểm soát") ?? string.Empty;
            result.PlateColorDescription = GetByLabel("Màu biển");
            result.VehicleType = GetByLabel("Loại phương tiện");
            result.ViolationTimeText = GetByLabel("Thời gian vi phạm");
            result.ViolationLocation = GetByLabel("Địa điểm vi phạm");
            result.ViolationBehavior = GetByLabel("Hành vi vi phạm");
            result.DetectingUnit = GetByLabel("Đơn vị phát hiện vi phạm");
            result.ResolutionPlaceText = GetByLabel("Nơi giải quyết vụ việc");

            ParseStatus(container, result);

            result.ViolationTime = TryParseViolationTime(result.ViolationTimeText);

            result.ResolutionUnits = ParseResolutionUnits(container);

            return result;
        }

        // ====== ✅ PARSE NHIỀU BLOCK TRONG CÙNG 1 form-horizontal ======
        public static List<TrafficViolationLookupResult> ParseManyFormHorizontal(string html)
        {
            var results = new List<TrafficViolationLookupResult>();

            if (string.IsNullOrWhiteSpace(html))
                return results;

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var container =
                doc.DocumentNode.SelectSingleNode("//div[contains(@class,'form-horizontal') and starts-with(@id,'bodyPrint')]")
                ?? doc.DocumentNode.SelectSingleNode("//div[contains(@class,'form-horizontal')]");

            if (container == null)
                return results;

            // Tách theo <hr> là cách ổn định nhất với layout bạn đưa
            var segments = new List<List<HtmlNode>>();
            var current = new List<HtmlNode>();

            foreach (var node in container.ChildNodes)
            {
                if (node.Name.Equals("hr", StringComparison.OrdinalIgnoreCase))
                {
                    if (current.Count > 0)
                    {
                        segments.Add(current);
                        current = new List<HtmlNode>();
                    }
                    continue;
                }

                // bỏ text node rỗng
                if (node.NodeType == HtmlNodeType.Text && string.IsNullOrWhiteSpace(node.InnerText))
                    continue;

                current.Add(node);
            }

            if (current.Count > 0)
                segments.Add(current);

            // Build html fragment cho từng segment rồi parse lại bằng hàm cũ
            foreach (var seg in segments)
            {
                var fragmentHtml =
                    "<div class='form-horizontal'>" +
                    string.Concat(seg.Select(n => n.OuterHtml)) +
                    "</div>";

                var one = ParseFormHorizontal(fragmentHtml);

                // Chỉ add nếu có biển số (tránh add block rỗng)
                if (!string.IsNullOrWhiteSpace(one.PlateNumber))
                    results.Add(one);
            }

            return results;
        }

        private static void ParseStatus(HtmlNode container, TrafficViolationLookupResult result)
        {
            var labelNodes = container.SelectNodes(".//label") ?? new HtmlNodeCollection(null);

            foreach (var lb in labelNodes)
            {
                var text = Clean(lb.InnerText);
                if (!ContainsKey(text, "Trạng thái")) continue;

                var row = lb.Ancestors("div")
                            .FirstOrDefault(a => a.GetAttributeValue("class", "").Contains("row"));

                if (row == null) continue;

                var badge = row.SelectSingleNode(".//span[contains(@class,'badge')]");
                if (badge == null) continue;

                result.StatusText = Clean(badge.InnerText);

                var cls = badge.GetAttributeValue("class", "");
                var match = Regex.Match(cls, @"\btext-\w+\b", RegexOptions.IgnoreCase);
                result.StatusCssClass = match.Success ? match.Value : null;

                return;
            }
        }

        private static List<ResolutionUnit> ParseResolutionUnits(HtmlNode container)
        {
            var units = new List<ResolutionUnit>();
            ResolutionUnit? current = null;

            var directGroups = container.ChildNodes
                .Where(n => n.Name.Equals("div", StringComparison.OrdinalIgnoreCase)
                            && n.GetAttributeValue("class", "").Contains("form-group"))
                .ToList();

            var nameRegex = new Regex(@"^\s*(\d+)\.\s*(.+)$");

            foreach (var g in directGroups)
            {
                var text = Clean(g.InnerText);
                if (string.IsNullOrWhiteSpace(text)) continue;

                if (ContainsKey(text, "Biển kiểm soát")
                    || ContainsKey(text, "Màu biển")
                    || ContainsKey(text, "Loại phương tiện")
                    || ContainsKey(text, "Thời gian vi phạm")
                    || ContainsKey(text, "Địa điểm vi phạm")
                    || ContainsKey(text, "Hành vi vi phạm")
                    || ContainsKey(text, "Trạng thái")
                    || ContainsKey(text, "Đơn vị phát hiện vi phạm")
                    || ContainsKey(text, "Nơi giải quyết vụ việc"))
                {
                    continue;
                }

                var m = nameRegex.Match(text);
                if (m.Success)
                {
                    current = new ResolutionUnit
                    {
                        Index = int.TryParse(m.Groups[1].Value, out var idx) ? idx : 0,
                        Name = m.Groups[2].Value.Trim()
                    };
                    units.Add(current);
                    continue;
                }

                if (current != null)
                {
                    if (text.StartsWith("Địa chỉ:", StringComparison.OrdinalIgnoreCase))
                    {
                        current.Address = text.Substring("Địa chỉ:".Length).Trim();
                        continue;
                    }

                    if (text.StartsWith("Số điện thoại liên hệ:", StringComparison.OrdinalIgnoreCase))
                    {
                        current.Phone = text.Substring("Số điện thoại liên hệ:".Length).Trim();
                        continue;
                    }

                    if (text.StartsWith("Số điện thoại:", StringComparison.OrdinalIgnoreCase))
                    {
                        current.Phone = text.Substring("Số điện thoại:".Length).Trim();
                        continue;
                    }
                }
            }

            return units;
        }

        private static DateTime? TryParseViolationTime(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            text = text.Trim();

            var vi = new CultureInfo("vi-VN");
            var formats = new[]
            {
                "HH:mm, dd/MM/yyyy",
                "H:mm, dd/MM/yyyy",
                "HH:mm dd/MM/yyyy",
                "H:mm dd/MM/yyyy"
            };

            if (DateTime.TryParseExact(text, formats, vi, DateTimeStyles.None, out var dt))
                return dt;

            if (DateTime.TryParse(text, vi, DateTimeStyles.None, out dt))
                return dt;

            return null;
        }

        private static string Clean(string? s)
            => string.IsNullOrWhiteSpace(s)
                ? ""
                : HtmlEntity.DeEntitize(s).Replace("\n", " ").Replace("\r", " ").Trim();

        private static bool ContainsKey(string haystack, string key)
        {
            if (string.IsNullOrWhiteSpace(haystack)) return false;

            var h = haystack.ToLowerInvariant().Replace(":", "").Trim();
            var k = key.ToLowerInvariant().Replace(":", "").Trim();

            return h.Contains(k);
        }
    }
}