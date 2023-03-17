import axios from 'axios'

const baseUrlList = ['http://127.0.0.1:9991/', 'http://172.16.3.250:9991/']




let rstUrl = 'Fail_At_DetectApiUrl.js.com'


let config= {
  'url':'/api/User/getVierificationCode',
  'timeout':1000,  
}

async function IsCanConnected(baseurl) {
  axios.defaults.baseURL = baseurl
  try {
    var rst = await axios.get('/api/User/getVierificationCode',config)
    let isOk = rst.status == 200
    return isOk
  } catch (error) {
    return false
  }
}

for (var url of baseUrlList) {
  let isOK = await IsCanConnected(url)
  console.info(`TryBaseUrl:${url}  ${isOK}`)
  if (isOK) {
    rstUrl = url
    break
  }
}

console.info('DetectApiUrl rst:', rstUrl)

export default rstUrl
