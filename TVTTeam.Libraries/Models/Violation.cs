
using System.Text.Json.Serialization;

namespace TVTTeam.Libraries.Models;


public class Violation
{
    [JsonPropertyName("BKS")]
    public string? licensePlate { get; set; }

    [JsonPropertyName("Màu biển")]
    public string? plateColor { get; set; }

    [JsonPropertyName("Loại phương tiện")]
    public string? vehicleType { get; set; }

    [JsonPropertyName("Thời gian vi phạm")]
    public string? violationTime { get; set; }

    [JsonPropertyName("Địa điểm vi phạm")]
    public string? violationLocation { get; set; }

    [JsonPropertyName("Hành vi vi phạm")]
    public string? violationBehavior { get; set; }

    [JsonPropertyName("Trạng thái")]
    public string? status { get; set; }

    [JsonPropertyName("Đơn vị phát hiện vi phạm")]
    public string? detectingUnit { get; set; }

    // JSON không có => property sẽ là null
    public string? caseHandlingUnit { get; set; }
}

/*
 * 
licensePlate
→ Biển số xe của phương tiện vi phạm.

plateColor
→ Màu nền và màu chữ của biển số.

vehicleType
→ Loại phương tiện (ô tô, xe máy, xe tải…).

violationTime
→ Thời gian xảy ra vi phạm (ngày/giờ).

violationLocation
→ Địa điểm cụ thể nơi ghi nhận hành vi vi phạm.

violationBehavior
→ Mã và mô tả hành vi vi phạm theo quy định.

status
→ Tình trạng hồ sơ vi phạm (đã xử phạt / chưa xử phạt).

detectingUnit
→ Đơn vị nghiệp vụ phát hiện và lập biên bản vi phạm.
 
caseHandlingUnit
→ Đơn vị hoặc cơ quan có trách nhiệm giải quyết hồ sơ vi phạm, xử lý thủ tục, ra quyết định xử phạt.
*/

public class ViolationNoItemException
{
    [JsonPropertyName("code")] //0: không tìm thấy
    public string? code { get; set; }
    [JsonPropertyName("message")] // No item to return was found
    public string? message { get; set; }
}