import React, { useState, useEffect } from 'react';
import axios from 'axios';

// Cấu hình URL API của bạn
const API_URL = 'https://localhost:xxxx/api/AnnualExport'; 

const AnnualExportManager = () => {
    const [data, setData] = useState([]);
    const [file, setFile] = useState(null);
    const [loading, setLoading] = useState(false);
    const [isUploading, setIsUploading] = useState(false);

    // 1. Hàm lấy danh sách từ Database
    const fetchList = async () => {
        setLoading(true);
        try {
            const response = await axios.get(`${API_URL}/get-all`);
            setData(response.data);
        } catch (error) {
            console.error("Lỗi khi tải danh sách:", error);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchList();
    }, []);

    // 2. Hàm xử lý khi chọn file
    const onFileChange = (e) => {
        setFile(e.target.files[0]);
    };

    // 3. Hàm xử lý Upload
    const onUpload = async () => {
        if (!file) {
            alert("Vui lòng chọn 1 file excel!");
            return;
        }

        const formData = new FormData();
        formData.append('file', file);
        formData.append('year', '2024'); // Có thể lấy từ một input khác nếu cần

        setIsUploading(true);
        try {
            const response = await axios.post(`${API_URL}/upload-excel`, formData, {
                headers: { 'Content-Type': 'multipart/form-data' }
            });
            alert(response.data.message);
            setFile(null); // Reset input file
            fetchList();   // Tải lại danh sách sau khi upload thành công
        } catch (error) {
            alert("Lỗi upload: " + (error.response?.data?.message || error.message));
        } finally {
            setIsUploading(false);
        }
    };

    return (
        <div className="p-6 max-w-7xl mx-auto space-y-8">
            {/* Header & Upload Section */}
            <div className="bg-white p-6 rounded-xl shadow-sm border border-gray-200">
                <h1 className="text-2xl font-bold text-gray-800 mb-6">Hệ thống quản lý STAnnualExport</h1>
                
                <div className="flex flex-col md:flex-row items-end gap-4 bg-blue-50 p-4 rounded-lg">
                    <div className="flex-1">
                        <label className="block text-sm font-medium text-blue-900 mb-2">Chọn file Excel báo cáo</label>
                        <input 
                            type="file" 
                            onChange={onFileChange}
                            accept=".xlsx, .xls"
                            className="block w-full text-sm text-gray-500 file:mr-4 file:py-2 file:px-4 file:rounded-full file:border-0 file:text-sm file:font-semibold file:bg-blue-600 file:text-white hover:file:bg-blue-700"
                        />
                    </div>
                    <button 
                        onClick={onUpload}
                        disabled={isUploading}
                        className={`px-8 py-2 rounded-full font-bold text-white transition-all ${isUploading ? 'bg-gray-400 cursor-not-allowed' : 'bg-green-600 hover:bg-green-700 shadow-lg hover:shadow-green-200'}`}
                    >
                        {isUploading ? 'Đang Import...' : 'Bắt đầu Import'}
                    </button>
                </div>
            </div>

            {/* List Section */}
            <div className="bg-white rounded-xl shadow-sm border border-gray-200 overflow-hidden">
                <div className="px-6 py-4 border-b border-gray-200 flex justify-between items-center">
                    <h2 className="text-lg font-semibold text-gray-700">Dữ liệu hiện có ({data.length} dòng)</h2>
                    <button onClick={fetchList} className="text-blue-600 hover:text-blue-800 text-sm font-medium">Làm mới dữ liệu</button>
                </div>

                <div className="overflow-x-auto">
                    <table className="w-full text-left text-sm">
                        <thead className="bg-gray-50 text-gray-600 font-medium border-b">
                            <tr>
                                <th className="px-6 py-3">Invoice</th>
                                <th className="px-6 py-3">SKU Code</th>
                                <th className="px-6 py-3">Style Name</th>
                                <th className="px-6 py-3 text-right">PCS Qty</th>
                                <th className="px-6 py-3 text-right">SAM</th>
                                <th className="px-6 py-3">Brand</th>
                                <th className="px-6 py-3">Year</th>
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {loading ? (
                                <tr>
                                    <td colSpan="7" className="text-center py-10 text-gray-400">Đang tải dữ liệu từ server...</td>
                                </tr>
                            ) : data.length === 0 ? (
                                <tr>
                                    <td colSpan="7" className="text-center py-10 text-gray-400">Chưa có dữ liệu nào trong database.</td>
                                </tr>
                            ) : (
                                data.map((item, index) => (
                                    <tr key={index} className="hover:bg-blue-50/50 transition-colors">
                                        <td className="px-6 py-4 font-medium text-gray-900">{item.invoice}</td>
                                        <td className="px-6 py-4 text-gray-600">{item.skuCode}</td>
                                        <td className="px-6 py-4 text-gray-600">{item.styleName}</td>
                                        <td className="px-6 py-4 text-right">{item.qtyPCS?.toLocaleString()}</td>
                                        <td className="px-6 py-4 text-right text-blue-600 font-bold">{item.sam}</td>
                                        <td className="px-6 py-4 text-gray-600">{item.brand}</td>
                                        <td className="px-6 py-4 text-gray-500">{item.year}</td>
                                    </tr>
                                ))
                            )}
                        </tbody>
                    </table>
                </div>
            </div>
        </div>
    );
};

export default AnnualExportManager;