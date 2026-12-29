// Tạo cấu hình Highcharts, các trang chỉ cần đưa dữ liệu vào

export const skillNames = ['Nghe hiểu', 'Phát âm', 'Vốn từ', 'Giao tiếp']
export const skillKeys = ['listening', 'pronunciation', 'vocabulary', 'communication']

// biểu đồ cột. series: [{ name, data }]
export const columnChart = (categories, series, max) => ({
  chart: { type: 'column' },
  xAxis: { categories },
  yAxis: { title: { text: undefined }, allowDecimals: false, max },
  legend: { enabled: series.length > 1 },
  plotOptions: { column: { borderRadius: 3, dataLabels: { enabled: series.length === 1 } } },
  series,
})

// biểu đồ đường
export const lineChart = (categories, series) => ({
  chart: { type: 'line' },
  xAxis: { categories },
  yAxis: { title: { text: 'Điểm' }, min: 0, max: 10, tickInterval: 2 },
  tooltip: { shared: true },
  series,
})

// biểu đồ tròn rỗng giữa. data: [{ name, y, color }]
export const donutChart = (name, data) => ({
  chart: { type: 'pie' },
  plotOptions: {
    pie: { innerSize: '60%', showInLegend: true, dataLabels: { enabled: true, format: '{point.y}' } },
  },
  series: [{ name, data }],
})

// biểu đồ radar 4 kỹ năng
export const radarChart = (series) => ({
  chart: { polar: true, type: 'area' },
  xAxis: { categories: skillNames, tickmarkPlacement: 'on', lineWidth: 0 },
  yAxis: { gridLineInterpolation: 'polygon', min: 0, max: 10, tickInterval: 2, lineWidth: 0 },
  plotOptions: { area: { fillOpacity: 0.2 } },
  tooltip: { shared: true },
  series: series.map((s) => ({ ...s, pointPlacement: 'on' })),
})
