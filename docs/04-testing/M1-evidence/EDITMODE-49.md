# Kết quả EditMode M1 (#49)

- **Trước khi bổ sung kiểm tra đồng hồ** — Theo [xác nhận của Yến trên PR #55](https://github.com/phanyen06ym-ien/du-an-ma/pull/55#discussion_r5083622609), ngày 29/12/2026, Unity 6000.3.30f1 chạy EditMode trên commit `2faf7f768b53c7945770fd2444c3db87616891bf` đạt **86/86**, 0 thất bại, 0 bỏ qua.
- **Sau khi bổ sung kiểm tra đồng hồ** — Commit test `dc06168baf73e6c290dc5a7d602910ba2172db2e`, 2026-12-29 12:21:43Z (UTC), Unity 6000.3.30f1 trên Windows, EditMode đạt **86/86**, 0 thất bại, 0 bỏ qua. Khi người chơi hoặc đối thủ mất mạng cuối sát hạn, thời gian còn lại giữ nguyên sau cả hai lần cập nhật 0,02 giây và 600 giây.

Bảng dưới đây trích từ XML của lần chạy bản tích hợp riêng lúc 17:08:33 UTC ngày 28/12/2026, trước khi bổ sung kiểm tra đồng hồ.

| Ca kiểm thử | Kết quả |
|---|---|
| `DuAnMa.Tests.FallDetectorTests.ChamBangColliderConVaGoc_ChiBaoMotLanChoDungNhanVat` | Đạt |
| `DuAnMa.Tests.FallDetectorTests.ChoiLai_NhanVatTungBiLoaiCoTheRoiTiep` | Đạt |
| `DuAnMa.Tests.FallDetectorTests.ChuaCoNguoiNghe_KhongKhoaNhanVat` | Đạt |
| `DuAnMa.Tests.FallDetectorTests.DaBiLoai_DuBiBatLaiCungKhongBaoRoi` | Đạt |
| `DuAnMa.Tests.FallDetectorTests.DangChoHoiSinh_DuBiBatLaiCungKhongBaoRoi` | Đạt |
| `DuAnMa.Tests.FallDetectorTests.HaiBenCungRoi_MoiBenDuocBaoMotLan` | Đạt |
| `DuAnMa.Tests.FallDetectorTests.HaiLanRoiCachNhauBoiHoiSinh_ChiTruBenRoi(Player,Opponent)` | Đạt |
| `DuAnMa.Tests.FallDetectorTests.HaiLanRoiCachNhauBoiHoiSinh_ChiTruBenRoi(Opponent,Player)` | Đạt |
| `DuAnMa.Tests.FallDetectorTests.KillZoneTatHoacKhongPhaiTrigger_KhongBaoRoi` | Đạt |
| `DuAnMa.Tests.FallDetectorTests.TestCubeCoRigidbody_NhungKhongCoFighter_BoQua` | Đạt |
| `DuAnMa.Tests.FallDetectorTests.VungTanCongChamTruoc_KhongChanVaChamCuaThan` | Đạt |
| `DuAnMa.Tests.FighterTests.BaoRoiHaiLan_VanChiChoHoiSinh` | Đạt |
| `DuAnMa.Tests.FighterTests.BiLoai_BoQuaLenhHoiSinhMuon_ChoPhepChoiLai` | Đạt |
| `DuAnMa.Tests.FighterTests.GanBenTrongInspector_DocDungBenVaCoRigidbody(Player)` | Đạt |
| `DuAnMa.Tests.FighterTests.GanBenTrongInspector_DocDungBenVaCoRigidbody(Opponent)` | Đạt |
| `DuAnMa.Tests.FighterTests.HoiSinh_DungViTriVaHuong_CoTheRoiTiep` | Đạt |
| `DuAnMa.Tests.FighterTests.ThieuDiemXuatHien_KhongBatLaiNhanVatTaiKillZone` | Đạt |
| `DuAnMa.Tests.LifeSystemTests.BatDau_DungSoMangDuocTruyenVao` | Đạt |
| `DuAnMa.Tests.LifeSystemTests.BatDau_MoiBenCoBaMang` | Đạt |
| `DuAnMa.Tests.LifeSystemTests.BatDau_TuChoiSoMangKhongHopLe(0)` | Đạt |
| `DuAnMa.Tests.LifeSystemTests.BatDau_TuChoiSoMangKhongHopLe(-1)` | Đạt |
| `DuAnMa.Tests.LifeSystemTests.ChoiLai_DatLaiCaHaiBenTheoCauHinhMoi` | Đạt |
| `DuAnMa.Tests.LifeSystemTests.HetMang_KhongXuongDuoiKhong(Player)` | Đạt |
| `DuAnMa.Tests.LifeSystemTests.HetMang_KhongXuongDuoiKhong(Opponent)` | Đạt |
| `DuAnMa.Tests.LifeSystemTests.MatMangCuoiCaHaiBen_GhiNhanDuCaHai` | Đạt |
| `DuAnMa.Tests.LifeSystemTests.MatMotMang_ChiTruBenBiRoi(Player,Opponent)` | Đạt |
| `DuAnMa.Tests.LifeSystemTests.MatMotMang_ChiTruBenBiRoi(Opponent,Player)` | Đạt |
| `DuAnMa.Tests.LifeSystemTests.ResetSai_GiuNguyenTrangThaiCu` | Đạt |
| `DuAnMa.Tests.LifeSystemTests.SaiBen_KhongTruNhamMangDoiThu` | Đạt |
| `DuAnMa.Tests.MatchConfigTests.CauHinhM1_AssetCoBaMangMoiBenVaThoiGianHopLe` | Đạt |
| `DuAnMa.Tests.MatchConfigTests.ThayDoiTrongInspector_DocDungGiaTriVaKhoiTaoHaiBen` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.BatDau_LaySoMangTuConfigVaBaoDuHaiBen` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.ChoBangKhong_VanChiMoLaiTuBuocVatLyTiepTheo` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.ChoiLai_XoaTrangThaiBiLoaiVaMoLaiPhatHienRoi` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.DoiThuGanNhamPlayer_BaoLoiVaDungKhoiDong` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.DungTran_KhongHoiSinhVaKhongNhanThemLuotRoi` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.HaiBenMatMangCuoiCungBuoc_GhiNhanCaHaiVaKhongHoiSinh` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.HaiBenRoiLechNhau_ChoHoiSinhDocLap` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.HetGio_DungHoiSinhVaBaoMotLanMoiTran` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.HetMang_DungDongHoVaKhongTruMangSauKetThuc(Player,OpponentWin)` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.HetMang_DungDongHoVaKhongTruMangSauKetThuc(Opponent,PlayerWin)` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.M1_BothLoseThreeLives_TwoRespawnsAndOneDraw` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.M1_FullDurationInPhysicsSteps_OneDrawAndFrozenState` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.M1_LastLifeAtDeadline_EndsOnce(True,OpponentWin)` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.M1_LastLifeAtDeadline_EndsOnce(False,PlayerWin)` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.M1_RespawnAtDeadline_NoLateRespawnOrSecondResult(Player,OpponentWin)` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.M1_RespawnAtDeadline_NoLateRespawnOrSecondResult(Opponent,PlayerWin)` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.M1_RestartDuringRespawn_NoStaleTimerOrDuplicateListener(Player)` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.M1_RestartDuringRespawn_NoStaleTimerOrDuplicateListener(Opponent)` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.M1_TimeoutWithRespawnAndReplay_OnlyOneResult(0,Draw)` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.M1_TimeoutWithRespawnAndReplay_OnlyOneResult(1,OpponentWin)` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.M1_TimeoutWithRespawnAndReplay_OnlyOneResult(2,PlayerWin)` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.MatMangCuoiCungBuoc_HoaBatKeThuTu(True)` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.MatMangCuoiCungBuoc_HoaBatKeThuTu(False)` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.MotLanRoi_ChiTruMotMang_HoiSinhDungCho_VaRoiLai(Player,Opponent)` | Đạt |
| `DuAnMa.Tests.MatchManagerTests.MotLanRoi_ChiTruMotMang_HoiSinhDungCho_VaRoiLai(Opponent,Player)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.ConMangConGio_ChuaKetThuc(3,3)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.ConMangConGio_ChuaKetThuc(1,3)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.ConMangConGio_ChuaKetThuc(3,1)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.ConMangConGio_ChuaKetThuc(1,1)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.HaiBenCungHetMang_Hoa(False)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.HaiBenCungHetMang_Hoa(True)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.HetGio_BangMang_Hoa(1)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.HetGio_BangMang_Hoa(2)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.HetGio_BangMang_Hoa(3)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.HetGio_BenNhieuMangHonThang(3,2,PlayerWin)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.HetGio_BenNhieuMangHonThang(2,1,PlayerWin)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.HetGio_BenNhieuMangHonThang(2,3,OpponentWin)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.HetGio_BenNhieuMangHonThang(1,3,OpponentWin)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.HetMangDungLucHetGio_BenConMangThang(0,2,OpponentWin)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.HetMangDungLucHetGio_BenConMangThang(2,0,PlayerWin)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.MotBenHetMang_BenConLaiThang(0,3,OpponentWin)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.MotBenHetMang_BenConLaiThang(0,1,OpponentWin)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.MotBenHetMang_BenConLaiThang(3,0,PlayerWin)` | Đạt |
| `DuAnMa.Tests.MatchRulesTests.MotBenHetMang_BenConLaiThang(1,0,PlayerWin)` | Đạt |
| `DuAnMa.Tests.MatchTimerTests.BatDau_Con600GiayVaChuaHetGio` | Đạt |
| `DuAnMa.Tests.MatchTimerTests.Chay600Giay_KhongLechQuaMotBuoc` | Đạt |
| `DuAnMa.Tests.MatchTimerTests.ChuaStart_KhongDem` | Đạt |
| `DuAnMa.Tests.MatchTimerTests.HetGio_BaoDungMotLan` | Đạt |
| `DuAnMa.Tests.MatchTimerTests.QuaGio_DungO0KhongAm` | Đạt |
| `DuAnMa.Tests.MatchTimerTests.Reset_VeBanDauVaBaoLaiDuoc` | Đạt |
| `DuAnMa.Tests.MatchTimerTests.Stop_DungDem_StartChayTiep` | Đạt |
| `DuAnMa.Tests.MatchTimerTests.ThoiGianKhongHopLe_BaoLoi(0.0f)` | Đạt |
| `DuAnMa.Tests.MatchTimerTests.ThoiGianKhongHopLe_BaoLoi(-1.0f)` | Đạt |
| `DuAnMa.Tests.MatchTimerTests.ThoiGianKhongHopLe_BaoLoi(float.NaN)` | Đạt |
| `DuAnMa.Tests.MatchTimerTests.Tick_TruDungThoiGian` | Đạt |
